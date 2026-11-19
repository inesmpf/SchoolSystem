using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class ClassesController : Controller
    {
        private readonly IClassRepository _classRepository;
        private readonly ICourseRepository _courseRepository;


        public ClassesController(
            IClassRepository classRepository,
            ICourseRepository courseRepository)
        {
            _classRepository = classRepository;
            _courseRepository = courseRepository;
        }


        // GET: Classes
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var classes = await _classRepository
                .GetAllWithCourse()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(classes);
        }


        // GET: Classes/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var schoolClass = await _classRepository.GetByIdWithCourseAsync(id);

            if (schoolClass == null)
            {
                return NotFound();
            }

            return View(schoolClass);
        }


        // GET: Classes/Create
        public async Task<IActionResult> Create()
        {
            await LoadCoursesAsync();

            return View();
        }

        // POST: Classes/Create
        [HttpPost]
        public async Task<IActionResult> Create(ClassViewModel model)
        {
            if (ModelState.IsValid && model.CourseId is int courseId)
            {
                if (await _classRepository.ExistsByNameAsync(model.Name))
                {
                    ModelState.AddModelError(nameof(model.Name), "A class with this name already exists.");
                }

                var courseExists = await _courseRepository.ExistAsync(courseId);

                if (!courseExists)
                {
                    ModelState.AddModelError(nameof(model.CourseId), "The selected course does not exist.");
                }

                if (ModelState.IsValid)
                {
                    var schoolClass = new Class
                    {
                        Name = model.Name,
                        CourseId = courseId
                    };

                    await _classRepository.CreateAsync(schoolClass);

                    TempData["Message"] = "Class created successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadCoursesAsync(model.CourseId);

            return View(model);
        }


        // GET: Classes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var schoolClass = await _classRepository.GetByIdAsync(id);

            if (schoolClass == null)
            {
                return NotFound();
            }

            var model = new ClassViewModel
            {
                Id = schoolClass.Id,
                Name = schoolClass.Name,
                CourseId = schoolClass.CourseId
            };

            await LoadCoursesAsync(model.CourseId);

            return View(model);
        }


        // POST: Classes/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ClassViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid && model.CourseId is int courseId)
            {
                if (await _classRepository.ExistsByNameAsync(model.Name, id))
                {
                    ModelState.AddModelError(nameof(model.Name), "A class with this name already exists.");
                }

                var courseExists = await _courseRepository.ExistAsync(courseId);

                if (!courseExists)
                {
                    ModelState.AddModelError(nameof(model.CourseId), "The selected course does not exist.");
                }

                if (ModelState.IsValid)
                {
                    var schoolClass = await _classRepository.GetByIdAsync(id);

                    if (schoolClass == null)
                    {
                        return NotFound();
                    }

                    schoolClass.Name = model.Name;
                    schoolClass.CourseId = courseId;

                    await _classRepository.UpdateAsync(schoolClass);

                    TempData["Message"] = "Class updated successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadCoursesAsync(model.CourseId);

            return View(model);
        }


        // GET: Classes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var schoolClass = await _classRepository.GetByIdWithCourseAsync(id);

            if (schoolClass == null)
            {
                return NotFound();
            }

            return View(schoolClass);
        }


        // POST: Classes/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var schoolClass = await _classRepository.GetByIdAsync(id);

            if (schoolClass == null)
            {
                return NotFound();
            }

            await _classRepository.DeleteAsync(schoolClass);

            TempData["Message"] = "Class deleted successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        private async Task LoadCoursesAsync(int? selectedCourseId = null)
        {
            var courses = await _courseRepository
                .GetAll()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.CourseId = new SelectList(
                courses,
                "Id",
                "Name",
                selectedCourseId);
        }
    }
}