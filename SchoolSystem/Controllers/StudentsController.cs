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
    [Authorize(Roles = "Employee")]
    public class StudentsController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly IUserHelper _userHelper;
        private readonly IBlobHelper _blobHelper;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IGradeRepository _gradeRepository;

        public StudentsController(
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IUserHelper userHelper,
            IEnrollmentRepository enrollmentRepository,
            IGradeRepository gradeRepository,
            IBlobHelper blobHelper)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _userHelper = userHelper;
            _enrollmentRepository = enrollmentRepository;
            _gradeRepository = gradeRepository;
            _blobHelper = blobHelper;
            
        }


        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = await _studentRepository
                .GetAllActiveWithUserAndEnrollments()
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .ToListAsync();

            return View(students);
        }


        // GET: Students/Details/5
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
        public async Task<IActionResult> Create()
        {
            await LoadStudentUsersAsync();
            await LoadClassesAsync();

            return View();
        }


        // POST: Students/Create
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
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentRepository.GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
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
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentRepository.GetByIdWithUserAndEnrollmentsAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            ViewBag.StudentPhotoUrl = _blobHelper.GetBlobSasUrl(student.StudentPhotoId, "students");

            return View(student);
        }


        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            await _studentRepository.DeactivateStudentAsync(id);

            TempData["Message"] = "Student deactivated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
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