using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly ICourseRepository _courseRepository;

        public CoursesController(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }


        // GET: Courses
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _courseRepository.GetAll().ToListAsync());
        }


        // GET: Courses/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _courseRepository.GetByIdAsync(id.Value);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }


        // GET: Courses/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: Courses/Create
        [HttpPost]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                course.Name = course.Name.Trim();

                if (await _courseRepository.ExistsByNameAsync(course.Name))
                {
                    ModelState.AddModelError(nameof(course.Name), "A course with this name already exists.");

                    return View(course);
                }

                await _courseRepository.CreateAsync(course);

                return RedirectToAction(nameof(Index));
            }

            return View(course);
        }


        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _courseRepository.GetByIdAsync(id.Value);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }


        // POST: Courses/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                course.Name = course.Name.Trim();

                if (await _courseRepository.ExistsByNameAsync(course.Name, course.Id))
                {
                    ModelState.AddModelError(nameof(course.Name), "A course with this name already exists.");

                    return View(course);
                }

                await _courseRepository.UpdateAsync(course);

                return RedirectToAction(nameof(Index));
            }

            return View(course);
        }


        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _courseRepository.GetByIdAsync(id.Value);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }


        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            try
            {
                await _courseRepository.DeleteAsync(course);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "This course cannot be deleted because it is associated with other records.");

                return View("Delete", course);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}