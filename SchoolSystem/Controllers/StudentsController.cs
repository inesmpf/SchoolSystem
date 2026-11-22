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

        public StudentsController(
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IUserHelper userHelper,
            IBlobHelper blobHelper)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _userHelper = userHelper;
            _blobHelper = blobHelper;
        }


        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = await _studentRepository
                .GetAllWithUserAndClass()
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .ToListAsync();

            return View(students);
        }


        // GET: Students/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentRepository
                .GetByIdWithUserAndClassAsync(id);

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

            if (ModelState.IsValid && model.UserId != null && model.ClassId is int classId)
            {
                var user = await _userHelper.GetUserByIdAsync(model.UserId);

                if (user == null)
                {
                    ModelState.AddModelError(nameof(model.UserId), "The selected user does not exist.");
                }

                else
                {
                    var role = await _userHelper.GetUserRoleAsync(user);

                    if (role != "Student")
                    {
                        ModelState.AddModelError(nameof(model.UserId), "The selected user must have the Student role.");
                    }
                }

                var existingStudent = await _studentRepository.GetByUserIdAsync(model.UserId);

                if (existingStudent != null)
                {
                    ModelState.AddModelError(nameof(model.UserId), "This user is already assigned to a student.");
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
                        ClassId = classId,
                        StudentPhotoId = photoId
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
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            var model = new StudentViewModel
            {
                Id = student.Id,
                UserId = student.UserId,
                ClassId = student.ClassId,
                StudentPhotoId = student.StudentPhotoId
            };

            await LoadStudentUsersAsync(student.UserId, student.UserId);

            await LoadClassesAsync(student.ClassId);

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

            if (ModelState.IsValid && model.UserId != null && model.ClassId is int classId)
            {
                var user = await _userHelper.GetUserByIdAsync(model.UserId);

                if (user == null)
                {
                    ModelState.AddModelError(nameof(model.UserId), "The selected user does not exist.");
                }

                else
                {
                    var role = await _userHelper.GetUserRoleAsync(user);

                    if (role != "Student")
                    {
                        ModelState.AddModelError(nameof(model.UserId), "The selected user must have the Student role.");
                    }
                }

                var existingStudent = await _studentRepository.GetByUserIdAsync(model.UserId);

                if (existingStudent != null && existingStudent.Id != id)
                {
                    ModelState.AddModelError(nameof(model.UserId), "This user is already assigned to another student.");
                }

                var classExists = await _classRepository.ExistAsync(classId);

                if (!classExists)
                {
                    ModelState.AddModelError(nameof(model.ClassId), "The selected class does not exist.");
                }

                if (ModelState.IsValid)
                {
                    student.UserId = model.UserId;
                    student.ClassId = classId;

                    if (model.StudentPhoto != null)
                    {
                        var oldPhotoId = student.StudentPhotoId;

                        var newPhotoId = await _blobHelper.UploadBlobAsync(model.StudentPhoto, "students");

                        student.StudentPhotoId = newPhotoId;

                        await _blobHelper.DeleteBlobAsync(oldPhotoId, "students");
                    }

                    await _studentRepository.UpdateAsync(student);

                    TempData["Message"] = "Student updated successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }
            }

            model.StudentPhotoId = student.StudentPhotoId;

            await LoadStudentUsersAsync(model.UserId, student.UserId);

            await LoadClassesAsync(model.ClassId);

            ViewBag.StudentPhotoUrl = _blobHelper.GetBlobSasUrl(student.StudentPhotoId, "students");

            return View(model);
        }


        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentRepository.GetByIdWithUserAndClassAsync(id);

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

            var photoId = student.StudentPhotoId;

            await _studentRepository.DeleteAsync(student);

            await _blobHelper.DeleteBlobAsync(photoId, "students");

            TempData["Message"] = "Student deleted successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        private async Task LoadClassesAsync(int? selectedClassId = null)
        {
            var classes = await _classRepository
                .GetAll()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.ClassId = new SelectList(
                classes,
                "Id",
                "Name",
                selectedClassId);
        }


        private async Task LoadStudentUsersAsync(string? selectedUserId = null, string? currentUserId = null)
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

                if (role == "Student" && (!assignedUserIds.Contains(user.Id) || user.Id == currentUserId))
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