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


        // GET: USERS
        public async Task<IActionResult> Index()
        {
            var users = await _userHelper.GetManagedUsersAsync();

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


        // GET: USERS/Create
        public IActionResult Create()
        {
            var model = new UserFormViewModel
            {
                Roles = _userHelper.GetComboRoles()
            };

            return View(model);
        }


        // POST: USERS/Create
        [HttpPost]
        public async Task<IActionResult> Create(UserFormViewModel model)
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

                        string myToken =
                            await _userHelper.GeneratePasswordResetTokenAsync(user);

                        string link = Url.Action(
                            "SetupPassword",
                            "Account",
                            new { token = myToken },
                            protocol: HttpContext.Request.Scheme);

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


        // GET: USERS/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            var user = await _userHelper.GetManagedUserByIdAsync(id);

            if (user == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            var role = await _userHelper.GetUserRoleAsync(user);

            var model = new UserFormViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = role,
                Roles = _userHelper.GetComboRoles()
            };

            return View(model);
        }


        // POST: USERS/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(UserFormViewModel model)
        {
            if (model.Role != "Employee" && model.Role != "Student")
            {
                ModelState.AddModelError("Role", "Invalid role.");
            }

            if (ModelState.IsValid)
            {
                var user = await _userHelper.GetManagedUserByIdAsync(model.Id);

                if (user == null)
                {
                    return new NotFoundViewResult("UserNotFound");
                }

                var currentRole = await _userHelper.GetUserRoleAsync(user);

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PhoneNumber = model.PhoneNumber;

                var result = await _userHelper.UpdateUserAsync(user);

                if (result.Succeeded)
                {
                    if (currentRole != model.Role)
                    {
                        await _userHelper.RemoveUserFromRoleAsync(user, currentRole);
                        await _userHelper.AddUserToRoleAsync(user, model.Role);
                    }

                    TempData["Message"] = "User updated successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    "The user couldn't be updated.");
            }

            model.Roles = _userHelper.GetComboRoles();

            return View(model);
        }


        // GET: USERS/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            var user = await _userHelper.GetManagedUserByIdAsync(id);

            if (user == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            var role = await _userHelper.GetUserRoleAsync(user);

            var model = new UserViewModel
            {
                User = user,
                Role = role
            };

            return View(model);
        }


        // GET: USERS/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            var user = await _userHelper.GetManagedUserByIdAsync(id);

            if (user == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            var role = await _userHelper.GetUserRoleAsync(user);

            var model = new UserViewModel
            {
                User = user,
                Role = role
            };

            return View(model);
        }


        // POST: USERS/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userHelper.GetManagedUserByIdAsync(id);

            if (user == null)
            {
                return new NotFoundViewResult("UserNotFound");
            }

            try
            {
                var result = await _userHelper.DeleteUserAsync(user);

                if (result.Succeeded)
                {
                    TempData["Message"] = "User deleted successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Index));
                }

                ViewBag.ErrorTitle = $"{user.FullName} couldn't be deleted.";
                ViewBag.ErrorMessage = "An error occurred while deleting the user.";
            }
            catch (DbUpdateException)
            {
                ViewBag.ErrorTitle = $"{user.FullName} is currently being used.";
                ViewBag.ErrorMessage = $"{user.FullName} can't be deleted because there is information associated with this user.";
            }

            return View("Error");
        }
    }
}