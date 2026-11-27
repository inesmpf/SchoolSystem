using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Helpers;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee,Admin")]
    public class AlertsController : Controller
    {
        private readonly IAlertRepository _alertRepository;
        private readonly IUserHelper _userHelper;

        public AlertsController(
            IAlertRepository alertRepository,
            IUserHelper userHelper)
        {
            _alertRepository = alertRepository;
            _userHelper = userHelper;
        }


        // GET: Alerts
        public async Task<IActionResult> Index()
        {
            var alerts = _alertRepository.GetAllWithUser();

            if (User.IsInRole("Employee"))
            {
                var user = await _userHelper.GetUserByEmailAsync(User.Identity!.Name!);

                if (user == null)
                {
                    return NotFound();
                }

                alerts = alerts.Where(a => a.CreatedByUserId == user.Id);
            }

            var result = await alerts
                .OrderBy(a => a.IsResolved)
                .ThenByDescending(a => a.CreatedAt)
                .Select(a => new AlertListViewModel
                {
                    Id = a.Id,
                    Title = a.Title,
                    Message = a.Message,
                    ReportedBy = a.CreatedByUser.FullName,
                    CreatedAt = a.CreatedAt,
                    Status = a.IsResolved ? "Resolved" : "Open",
                    StatusCssClass = a.IsResolved
                        ? "bg-success"
                        : "bg-warning text-dark"
                })
                .ToListAsync();

            return View(result);
        }


        // GET: Alerts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var alert = await _alertRepository.GetByIdWithUserAsync(id);

            if (alert == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Employee"))
            {
                var user = await _userHelper.GetUserByEmailAsync(User.Identity!.Name!);

                if (user == null || alert.CreatedByUserId != user.Id)
                {
                    return NotFound();
                }
            }

            return View(alert);
        }


        // GET: Alerts/Create
        [Authorize(Roles = "Employee")]
        public IActionResult Create()
        {
            return View();
        }


        // POST: Alerts/Create
        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create(AlertEntryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userHelper.GetUserByEmailAsync(User.Identity!.Name!);

            if (user == null)
            {
                return NotFound();
            }

            var alert = new Alert
            {
                Title = model.Title.Trim(),
                Message = model.Message.Trim(),
                CreatedAt = DateTime.Now,
                CreatedByUserId = user.Id,
                IsResolved = false
            };

            await _alertRepository.CreateAsync(alert);

            TempData["Message"] = "Alert submitted successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // POST: Alerts/Resolve/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resolve(int id)
        {
            var alert = await _alertRepository.GetByIdAsync(id);

            if (alert == null)
            {
                return NotFound();
            }

            if (!alert.IsResolved)
            {
                alert.IsResolved = true;
                alert.ResolvedAt = DateTime.Now;

                await _alertRepository.UpdateAsync(alert);

                TempData["Message"] = "Alert resolved successfully.";
                TempData["MessageType"] = "success";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}