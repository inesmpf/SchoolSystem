using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Helpers;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserHelper _userHelper;


        public UsersController(IUserHelper userHelper)
        {
            _userHelper = userHelper;
        }


        public async Task<IActionResult> Index()
        {
            var users = await _userHelper.GetAllUsers().ToListAsync();

            var model = new List<UserViewModel>();

            foreach (var user in users)
            {
                var role = await _userHelper.GetUserRoleAsync(user);

                model.Add(new UserViewModel
                {
                    User = user,
                    Role = role
                });
            }

            return View(model);
        }


        public IActionResult Create()
        {
            var model = new CreateUserViewModel
            {
                Roles = _userHelper.GetComboRoles()
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (model.Role != "Employee" && model.Role != "Student")
            {
                ModelState.AddModelError("Role", "Invalid role.");
            }

            if (ModelState.IsValid)
            {
                var user = await _userHelper.GetUserByEmailAsync(model.Username);

                if (user == null)
                {
                    user = new User
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Username,
                        UserName = model.Username,
                        PhoneNumber = model.PhoneNumber
                    };

                    var result = await _userHelper.AddUserAsync(user);

                    if (result.Succeeded)
                    {
                        await _userHelper.AddUserToRoleAsync(user, model.Role);

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError(
                        string.Empty,
                        "The user couldn't be created.");
                }
                else
                {
                    ModelState.AddModelError(
                        "Username",
                        "There is already a user with this email.");
                }
            }

            model.Roles = _userHelper.GetComboRoles();

            return View(model);
        }
    }
}
