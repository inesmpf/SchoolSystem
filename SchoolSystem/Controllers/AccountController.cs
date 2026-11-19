using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Helpers;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserHelper _userHelper;

        private readonly IMailHelper _mailHelper;

        private readonly IProfileHelper _profileHelper;


        public AccountController(IUserHelper userHelper, IMailHelper mailHelper, IProfileHelper profileHelper)
        {
            _userHelper = userHelper;
            _mailHelper = mailHelper;
            _profileHelper = profileHelper;
        }


        // GET: ACCOUNT/Login
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }


        // POST: ACCOUNT/Login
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

            ModelState.AddModelError(string.Empty, "Invalid email or password.");

            return View(model);
        }


        // GET: ACCOUNT/Logout
        public async Task<IActionResult> Logout()
        {
            await _userHelper.LogoutAsync();

            return RedirectToAction("Index", "Home");
        }


        // GET: ACCOUNT/SetupPassword
        public IActionResult SetupPassword(string token)
        {
            var model = new SetPasswordViewModel
            {
                Token = token
            };

            return View(model);
        }


        // POST: ACCOUNT/SetupPassword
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


        // GET: ACCOUNT/RecoverPassword
        public IActionResult RecoverPassword()
        {
            return View();
        }


        // POST: ACCOUNT/RecoverPassword
        [HttpPost]
        public async Task<IActionResult> RecoverPassword(RecoverPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userHelper.GetUserByEmailAsync(model.Email);

                if (user != null)
                {
                    var myToken = await _userHelper.GeneratePasswordResetTokenAsync(user);

                    var link = Url.Action(
                        "ResetPassword",
                        "Account",
                        new
                        {
                            token = myToken,
                            email = model.Email
                        },
                        protocol: HttpContext.Request.Scheme);

                    _mailHelper.SendEmail(
                        model.Email,
                        "SchoolSystem Password Recovery",
                        $"<h1>Password Recovery</h1>" +
                        $"To reset your password click in this link:</br></br>" +
                        $"<a href=\"{link}\">Reset Password</a>");
                }

                ViewBag.Message = "If an account exists for this email, password recovery instructions have been sent.";

                return View();
            }

            return View(model);
        }


        // GET: ACCOUNT/ResetPassword
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                return RedirectToAction(nameof(Login));
            }

            var model = new SetPasswordViewModel
            {
                UserName = email,
                Token = token
            };

            return View(model);
        }


        // POST: ACCOUNT/ResetPassword
        [HttpPost]
        public async Task<IActionResult> ResetPassword(SetPasswordViewModel model)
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
                        ViewBag.Message = "Password reset successfully.";

                        return View();
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }

                else
                {
                    ModelState.AddModelError(string.Empty, "Unable to reset the password.");
                }
            }

            return View(model);
        }


        // GET: ACCOUNT/Profile
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userHelper.GetUserByEmailAsync(User.Identity.Name);

            if (user == null)
            {
                return NotFound();
            }

            var role = await _userHelper.GetUserRoleAsync(user);

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = role,
                ImageFullPath = _profileHelper.GetImageFullPath(user.ImageId)
            };

            return View(model);
        }


        // POST: ACCOUNT/Profile
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userHelper.GetUserByEmailAsync(User.Identity.Name);

            if (user == null)
            {
                return NotFound();
            }

            string? imageError = _profileHelper.ValidateImage(model.ImageFile);

            if (imageError != null)
            {
                ModelState.AddModelError("ImageFile", imageError);
            }

            if (ModelState.IsValid)
            {
                var result = await _profileHelper.UpdateProfileAsync(user, model);

                if (result.Succeeded)
                {
                    TempData["Message"] = "Profile updated successfully.";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(Profile));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            model.Email = user.Email;
            model.Role = await _userHelper.GetUserRoleAsync(user);
            model.ImageFullPath = _profileHelper.GetImageFullPath(user.ImageId);

            return View(model);
        }


        // GET: ACCOUNT/NotAuthorized
        public IActionResult NotAuthorized()
        {
            return View();
        }
    }
}
