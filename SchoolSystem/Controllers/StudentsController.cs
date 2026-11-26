using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Helpers;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee,Student")]
    public class StudentsController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly IClassSubjectRepository _classSubjectRepository;
        private readonly IUserHelper _userHelper;
        private readonly IBlobHelper _blobHelper;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IGradeRepository _gradeRepository;

        public StudentsController(
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IClassSubjectRepository classSubjectRepository,
            IUserHelper userHelper,
            IEnrollmentRepository enrollmentRepository,
            IGradeRepository gradeRepository,
            IBlobHelper blobHelper)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _classSubjectRepository = classSubjectRepository;
            _userHelper = userHelper;
            _enrollmentRepository = enrollmentRepository;
            _gradeRepository = gradeRepository;
            _blobHelper = blobHelper;
            
        }


        // GET: Students
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Index(string status = "active")
        {
            IQueryable<Student> students;

            if (status == "inactive")
            {
                students = _studentRepository.GetAllInactiveWithUserAndEnrollments();
            }
            else
            {
                students = _studentRepository.GetAllActiveWithUserAndEnrollments();

                status = "active";
            }

            var studentList = await students
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .ToListAsync();

            ViewBag.CurrentStatus = status;

            return View(studentList);
        }


        // GET: Students/Details/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentRepository
                .GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            ViewBag.StudentPhotoUrl = _blobHelper.GetBlobSasUrl(
                student.StudentPhotoId,
                "students");

            return View(student);
        }


        // GET: Students/Create
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create()
        {
            await LoadStudentUsersAsync();
            await LoadClassesAsync();

            return View();
        }


        // POST: Students/Create
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            if (model.StudentPhoto == null)
            {
                ModelState.AddModelError(nameof(model.StudentPhoto), "Please select a student photo.");
            }

            if (ModelState.IsValid && model.UserId != null && model.ClassId is int classId && model.BirthDate is DateTime birthDate)
            {
                var user = await _userHelper.GetUserByIdAsync(model.UserId);

                if (user == null)
                {
                    ModelState.AddModelError(nameof(model.UserId), "The selected e-mail does not exist.");
                }

                else
                {
                    var role = await _userHelper.GetUserRoleAsync(user);

                    if (role != "Student")
                    {
                        ModelState.AddModelError(nameof(model.UserId), "The selected e-mail must have the Student role.");
                    }
                }

                var existingStudent = await _studentRepository.GetByUserIdAsync(model.UserId);

                if (existingStudent != null)
                {
                    ModelState.AddModelError(nameof(model.UserId), "This e-mail is already assigned to a student.");
                }

                var classExists = await _classRepository.ExistAsync(classId);

                if (!classExists)
                {
                    ModelState.AddModelError(nameof(model.ClassId), "The selected class does not exist.");
                }

                if (ModelState.IsValid)
                {
                    var photoId = await _blobHelper.UploadBlobAsync(model.StudentPhoto!, "students");

                    var student = new Student
                    {
                        UserId = model.UserId,
                        BirthDate = birthDate,
                        Address = model.Address,
                        StudentPhotoId = photoId,

                        Enrollments = new List<Enrollment>
                        {
                            new Enrollment
                            {
                                ClassId = classId,
                                IsActive = true
                            }
                        }
                    };

                    await _studentRepository.CreateAsync(student);

                    TempData["Message"] = "Student created successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadStudentUsersAsync(model.UserId);
            await LoadClassesAsync(model.ClassId);

            return View(model);
        }


        // GET: Students/Edit/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentRepository.GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            if (!student.IsActive)
            {
                TempData["Message"] = "Inactive students cannot be edited. Reactivate the student first.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index), new { status = "inactive" });
            }

            var activeEnrollment = student.Enrollments.FirstOrDefault(e => e.IsActive);

            if (activeEnrollment == null)
            {
                return NotFound();
            }

            var model = new StudentViewModel
            {
                Id = student.Id,
                UserId = student.UserId,
                Email = student.User.Email,
                BirthDate = student.BirthDate,
                Address = student.Address,
                ClassId = activeEnrollment.ClassId,
                StudentPhotoId = student.StudentPhotoId
            };

            await LoadClassesAsync(activeEnrollment.ClassId);

            ViewBag.StudentPhotoUrl = _blobHelper.GetBlobSasUrl(student.StudentPhotoId, "students");

            return View(model);
        }


        // POST: Students/Edit/5
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, StudentViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            if (!student.IsActive)
            {
                TempData["Message"] = "Inactive students cannot be edited. Reactivate the student first.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index), new { status = "inactive" });
            }

            if (ModelState.IsValid && model.ClassId is int classId && model.BirthDate is DateTime birthDate)
            {
                var classExists = await _classRepository.ExistAsync(classId);

                if (!classExists)
                {
                    ModelState.AddModelError(nameof(model.ClassId), "The selected class does not exist.");
                }

                if (ModelState.IsValid)
                {
                    student.BirthDate = birthDate;
                    student.Address = model.Address;

                    if (model.StudentPhoto != null)
                    {
                        var oldPhotoId = student.StudentPhotoId;

                        var newPhotoId = await _blobHelper.UploadBlobAsync(model.StudentPhoto, "students");

                        student.StudentPhotoId = newPhotoId;

                        await _blobHelper.DeleteBlobAsync(oldPhotoId, "students");
                    }

                    await _studentRepository.UpdateAsync(student);

                    await _enrollmentRepository.ChangeActiveEnrollmentAsync(student.Id, classId);

                    TempData["Message"] = "Student updated successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }
            }

            model.UserId = student.UserId;
            model.StudentPhotoId = student.StudentPhotoId;

            var user = await _userHelper.GetUserByIdAsync(student.UserId);

            if (user != null)
            {
                model.Email = user.Email;
            }

            await LoadClassesAsync(model.ClassId);

            ViewBag.StudentPhotoUrl = _blobHelper.GetBlobSasUrl(
                student.StudentPhotoId,
                "students");

            return View(model);
        }


        // GET: Students/Delete/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentRepository.GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            if (!student.IsActive)
            {
                TempData["Message"] = "This student is already inactive.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index), new { status = "inactive" });
            }

            ViewBag.StudentPhotoUrl = _blobHelper.GetBlobSasUrl(student.StudentPhotoId, "students");

            return View(student);
        }


        // POST: Students/Delete/5
        [Authorize(Roles = "Employee")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            if (!student.IsActive)
            {
                TempData["Message"] = "This student is already inactive.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index), new { status = "inactive" });
            }

            await _studentRepository.DeactivateStudentAsync(id);

            TempData["Message"] = "Student deactivated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: Students/Reactivate/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Reactivate(int id)
        {
            var student = await _studentRepository.GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            if (student.IsActive)
            {
                TempData["Message"] = "This student is already active.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

            var classes = await _classRepository
                .GetAll()
                .OrderByDescending(c => c.AcademicYear)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var model = new ReactivateStudentViewModel
            {
                Id = student.Id,
                StudentNumber = student.Id,
                StudentName = $"{student.User.FirstName} {student.User.LastName}",
                Email = student.User.Email ?? string.Empty,
                Classes = classes
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = $"{c.Name} ({c.AcademicYear})"
                    })
                    .ToList()
            };

            return View(model);
        }


        // POST: Students/Reactivate/5
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Reactivate(int id, ReactivateStudentViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var student = await _studentRepository.GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            if (student.IsActive)
            {
                TempData["Message"] = "This student is already active.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

            if (model.ClassId is int classId)
            {
                var classExists = await _classRepository.ExistAsync(classId);

                if (!classExists)
                {
                    ModelState.AddModelError(
                        nameof(model.ClassId),
                        "The selected class does not exist.");
                }
            }

            if (ModelState.IsValid && model.ClassId is int selectedClassId)
            {
                await _studentRepository
                    .ReactivateStudentAsync(student.Id, selectedClassId);

                TempData["Message"] = "Student reactivated successfully.";
                TempData["MessageType"] = "success";

                return RedirectToAction(nameof(Index), new { status = "active" });
            }

            var classes = await _classRepository
                .GetAll()
                .OrderByDescending(c => c.AcademicYear)
                .ThenBy(c => c.Name)
                .ToListAsync();

            model.StudentNumber = student.Id;
            model.StudentName = $"{student.User.FirstName} {student.User.LastName}";
            model.Email = student.User.Email ?? string.Empty;

            model.Classes = classes
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.Name} ({c.AcademicYear})",
                    Selected = c.Id == model.ClassId
                })
                .ToList();

            return View(model);
        }


        // GET: Students/MyCourse
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyCourse()
        {
            var user = await _userHelper.GetUserByEmailAsync(User.Identity!.Name!);

            if (user == null)
            {
                return NotFound();
            }

            var student = await _studentRepository
                .GetAllActiveWithUserAndEnrollments()
                .FirstOrDefaultAsync(s => s.UserId == user.Id);

            if (student == null)
            {
                return NotFound();
            }

            var activeEnrollment = student.Enrollments.FirstOrDefault(e => e.IsActive);

            if (activeEnrollment == null)
            {
                return NotFound();
            }

            var schoolClass = await _classRepository.GetByIdWithCourseAsync(activeEnrollment.ClassId);

            if (schoolClass == null)
            {
                return NotFound();
            }

            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(schoolClass.Id);

            var subjects = classSubjects
                .OrderBy(cs => cs.Subject.Name)
                .Select(cs => cs.Subject)
                .ToList();

            var model = new MyCourseViewModel
            {
                CourseName = schoolClass.Course.Name,
                ClassName = schoolClass.Name,
                AcademicYear = schoolClass.AcademicYear,
                Shift = schoolClass.Shift,
                TotalWeeklyHours = subjects.Sum(s => s.WeeklyHours),
                Subjects = subjects
            };

            return View(model);
        }


        private async Task LoadClassesAsync(int? selectedClassId = null)
        {
            var classes = await _classRepository
                .GetAll()
                .OrderByDescending(c => c.AcademicYear)
                .ThenBy(c => c.Name)
                .ToListAsync();

            ViewBag.ClassId = classes
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.Name} ({c.AcademicYear})",
                    Selected = c.Id == selectedClassId
                })
                .ToList();
        }


        private async Task LoadStudentUsersAsync(string? selectedUserId = null)
        {
            var assignedUserIds = await _studentRepository
                .GetAll()
                .Select(s => s.UserId)
                .ToListAsync();

            var users = await _userHelper
                .GetAllUsers()
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToListAsync();

            var items = new List<SelectListItem>();

            foreach (var user in users)
            {
                var role = await _userHelper.GetUserRoleAsync(user);

                if (role == "Student" && !assignedUserIds.Contains(user.Id))
                {
                    items.Add(new SelectListItem
                    {
                        Value = user.Id,
                        Text = $"{user.FirstName} {user.LastName} ({user.Email})",
                        Selected = user.Id == selectedUserId
                    });
                }
            }

            ViewBag.UserId = items;
        }
    }
}