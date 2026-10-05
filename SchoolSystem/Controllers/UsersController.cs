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
        private readonly IMailHelper _mailHelper;


        public UsersController(IUserHelper userHelper, IMailHelper mailHelper)
        {
            _userHelper = userHelper;
            _mailHelper = mailHelper;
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

                        string myToken = await _userHelper.GeneratePasswordResetTokenAsync(user);

                        string link = Url.Action(
                            "SetupPassword",
                            "Account",
                            new { token = myToken }, protocol: HttpContext.Request.Scheme);

                        Response response = _mailHelper.SendEmail(
                            model.Username,
                            "SchoolSystem Password Setup",
                            $"<h1>Set Your Password</h1>" +
                            $"To set your password click in this link:</br></br>" +
                            $"<a href=\"{link}\">Set Password</a>");

                        if (response.IsSuccess)
                        {
                            TempData["Message"] =
                                "User created successfully. The password setup email has been sent.";

                            TempData["MessageType"] = "success";
                        }
                        else
                        {
                            TempData["Message"] =
                                "User created successfully, but the password setup email couldn't be sent.";

                            TempData["MessageType"] = "warning";
                        }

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
