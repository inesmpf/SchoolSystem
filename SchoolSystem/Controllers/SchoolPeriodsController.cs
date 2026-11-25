using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class SchoolPeriodsController : Controller
    {
        private readonly ISchoolPeriodRepository _schoolPeriodRepository;


        public SchoolPeriodsController(ISchoolPeriodRepository schoolPeriodRepository)
        {
            _schoolPeriodRepository = schoolPeriodRepository;
        }


        // GET: SchoolPeriods
        public async Task<IActionResult> Index()
        {
            var model = await _schoolPeriodRepository
                .GetAll()
                .OrderByDescending(sp => sp.AcademicYear)
                .ThenBy(sp => sp.Term)
                .Select(sp => new SchoolPeriodIndexViewModel
                {
                    Id = sp.Id,
                    AcademicYear = sp.AcademicYear,
                    Term = sp.Term,
                    IsClosed = sp.IsClosed,
                    HasGrades = sp.Grades.Any()
                })
                .ToListAsync();

            return View(model);
        }


        // GET: SchoolPeriods/Create
        public IActionResult Create()
        {
            return View(new SchoolPeriodViewModel());
        }


        // POST: SchoolPeriods/Create
        [HttpPost]
        public async Task<IActionResult> Create(SchoolPeriodViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.AcademicYear) && model.Term.HasValue)
            {
                var exists = await _schoolPeriodRepository.ExistsAsync(
                            model.AcademicYear.Trim(),
                            model.Term.Value);

                if (exists)
                {
                    ModelState.AddModelError(nameof(model.Term), "This school period already exists for the selected academic year.");
                }
            }


            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var schoolPeriod = new SchoolPeriod
            {
                AcademicYear = model.AcademicYear.Trim(),
                Term = model.Term!.Value,
                IsClosed = false
            };

            await _schoolPeriodRepository.CreateAsync(schoolPeriod);


            TempData["Message"] = "School period created successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // POST: SchoolPeriods/Close/5
        [HttpPost]
        public async Task<IActionResult> Close(int id)
        {
            var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(id);

            if (schoolPeriod == null)
            {
                return NotFound();
            }

            if (schoolPeriod.IsClosed)
            {
                TempData["Message"] = "The school period is already closed.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }


            schoolPeriod.IsClosed = true;

            await _schoolPeriodRepository.UpdateAsync(schoolPeriod);


            TempData["Message"] = "School period closed successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // POST: SchoolPeriods/Reopen/5
        [HttpPost]
        public async Task<IActionResult> Reopen(int id)
        {
            var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(id);

            if (schoolPeriod == null)
            {
                return NotFound();
            }

            if (!schoolPeriod.IsClosed)
            {
                TempData["Message"] = "The school period is already open.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }


            schoolPeriod.IsClosed = false;

            await _schoolPeriodRepository.UpdateAsync(schoolPeriod);


            TempData["Message"] = "School period reopened successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: SchoolPeriods/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(id);

            if (schoolPeriod == null)
            {
                return NotFound();
            }

            if (await _schoolPeriodRepository.HasGradesAsync(id))
            {
                TempData["Message"] = "This school period cannot be edited because it already has grades.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }


            var model = new SchoolPeriodViewModel
            {
                Id = schoolPeriod.Id,
                AcademicYear = schoolPeriod.AcademicYear,
                Term = schoolPeriod.Term
            };

            return View(model);
        }


        // POST: SchoolPeriods/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, SchoolPeriodViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(id);

            if (schoolPeriod == null)
            {
                return NotFound();
            }

            if (await _schoolPeriodRepository.HasGradesAsync(id))
            {
                TempData["Message"] = "This school period cannot be edited because it already has grades.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }


            if (!string.IsNullOrWhiteSpace(model.AcademicYear) && model.Term.HasValue)
            {
                var exists = await _schoolPeriodRepository.ExistsAsync(
                            model.AcademicYear.Trim(),
                            model.Term.Value,
                            id);

                if (exists)
                {
                    ModelState.AddModelError(nameof(model.Term), "This school period already exists for the selected academic year.");
                }
            }


            if (!ModelState.IsValid)
            {
                return View(model);
            }


            schoolPeriod.AcademicYear = model.AcademicYear.Trim();
            schoolPeriod.Term = model.Term!.Value;

            await _schoolPeriodRepository.UpdateAsync(schoolPeriod);


            TempData["Message"] = "School period updated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: SchoolPeriods/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(id);

            if (schoolPeriod == null)
            {
                return NotFound();
            }

            if (await _schoolPeriodRepository.HasGradesAsync(id))
            {
                TempData["Message"] = "This school period cannot be deleted because it already has grades.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

            return View(schoolPeriod);
        }


        // POST: SchoolPeriods/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(id);

            if (schoolPeriod == null)
            {
                return NotFound();
            }

            if (await _schoolPeriodRepository.HasGradesAsync(id))
            {
                TempData["Message"] = "This school period cannot be deleted because it already has grades.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }


            await _schoolPeriodRepository.DeleteAsync(schoolPeriod);


            TempData["Message"] = "School period deleted successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }
    }
}