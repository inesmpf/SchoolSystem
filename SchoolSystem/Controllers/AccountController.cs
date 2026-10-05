using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Helpers;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserHelper _userHelper;


        public AccountController(IUserHelper userHelper)
        {
            _userHelper = userHelper;
        }


        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _userHelper.LoginAsync(model);

                if (result.Succeeded)
                {
                    if (this.Request.Query.Keys.Contains("ReturnUrl"))
                    {
                        return Redirect(this.Request.Query["ReturnUrl"].First());
                    }

                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError(string.Empty, "Failed to login");

            return View(model);
        }


        public async Task<IActionResult> Logout()
        {
            await _userHelper.LogoutAsync();

            return RedirectToAction("Index", "Home");
        }


        public IActionResult SetupPassword(string token)
        {
            var model = new SetPasswordViewModel
            {
                Token = token
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> SetupPassword(SetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userHelper.GetUserByEmailAsync(model.UserName);

                if (user != null)
                {
                    var result = await _userHelper.ResetPasswordAsync(
                        user,
                        model.Token,
                        model.Password);

                    if (result.Succeeded)
                    {
                        var emailToken =
                            await _userHelper.GenerateEmailConfirmationTokenAsync(user);

                        var emailResult =
                            await _userHelper.ConfirmEmailAsync(user, emailToken);

                        if (emailResult.Succeeded)
                        {
                            ViewBag.Message =
                                "Password set successfully. You can now login.";

                            return View();
                        }

                        ViewBag.Message = "The email couldn't be confirmed.";

                        return View(model);
                    }

                    ViewBag.Message = "Error while resetting the password.";

                    return View(model);
                }

                ViewBag.Message = "User not found.";
            }

            return View(model);
        }


        public IActionResult NotAuthorized()
        {
            return View();
        }
    }
}
