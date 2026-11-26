using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SchoolSettingsController : Controller
    {
        private readonly ISchoolSettingRepository _schoolSettingRepository;

        public SchoolSettingsController(
            ISchoolSettingRepository schoolSettingRepository)
        {
            _schoolSettingRepository = schoolSettingRepository;
        }


        // GET: SchoolSettings
        public async Task<IActionResult> Index()
        {
            var settings = await _schoolSettingRepository.GetCurrentAsync();

            return View(settings ?? new SchoolSetting());
        }


        // POST: SchoolSettings
        [HttpPost]
        public async Task<IActionResult> Index(SchoolSetting model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var settings = await _schoolSettingRepository.GetCurrentAsync();

            if (settings == null)
            {
                var newSettings = new SchoolSetting
                {
                    MaximumAbsencePercentage = model.MaximumAbsencePercentage
                };

                await _schoolSettingRepository.CreateAsync(newSettings);
            }
            else
            {
                settings.MaximumAbsencePercentage = model.MaximumAbsencePercentage;

                await _schoolSettingRepository.UpdateAsync(settings);
            }

            TempData["Message"] = "School settings updated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }
    }
}