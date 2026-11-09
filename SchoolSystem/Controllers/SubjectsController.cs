using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SubjectsController : Controller
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectsController(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }


        // GET: Subjects
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _subjectRepository.GetAll().ToListAsync());
        }


        // GET: Subjects/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _subjectRepository.GetByIdAsync(id.Value);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }


        // GET: Subjects/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: Subjects/Create
        [HttpPost]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                subject.Name = subject.Name.Trim();

                if (await _subjectRepository.ExistsByNameAsync(subject.Name))
                {
                    ModelState.AddModelError(
                        nameof(subject.Name),
                        "A subject with this name already exists.");

                    return View(subject);
                }

                await _subjectRepository.CreateAsync(subject);

                return RedirectToAction(nameof(Index));
            }

            return View(subject);
        }


        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _subjectRepository.GetByIdAsync(id.Value);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }


        // POST: Subjects/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Subject subject)
        {
            if (id != subject.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                subject.Name = subject.Name.Trim();

                if (await _subjectRepository.ExistsByNameAsync(subject.Name, subject.Id))
                {
                    ModelState.AddModelError(
                        nameof(subject.Name),
                        "A subject with this name already exists.");

                    return View(subject);
                }

                await _subjectRepository.UpdateAsync(subject);

                return RedirectToAction(nameof(Index));
            }

            return View(subject);
        }


        // GET: Subjects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _subjectRepository.GetByIdAsync(id.Value);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }


        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
            {
                return NotFound();
            }

            try
            {
                await _subjectRepository.DeleteAsync(subject);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "This subject cannot be deleted because it is associated with other records.");

                return View("Delete", subject);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}