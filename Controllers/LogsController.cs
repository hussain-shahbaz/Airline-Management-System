using Microsoft.AspNetCore.Mvc;
using AirlineMS.DataAccess;
using AirlineMS.Models;
using AirlineMS.Models.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace AirlineMS.Controllers
{
    public class LogsController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {

                var user = UserDL.validLogin(model);
                if (user != null)
                {
                    if (user.Role == "admin")
                        return RedirectToAction("Index", "User");
                    else
                        return RedirectToAction("Index", "BookFlights", new { user_id = user.UserID });
                }
                else
                {
                    ModelState.AddModelError("", "Email or password is incorrect.");
                    return View(model);
                }
            }
            return View(model);
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = UserDL.AddUser(model);

                if (success.Item1)
                {
                    TempData["SuccessMessage"] = "Account created successfully. Please log in with your credentials.";
                    return RedirectToAction("Login", "Logs");
                }
                else
                {
                    
                    ModelState.AddModelError("", success.Item2.ToString());
                    

                    return View(model);
                }
            }
            return View(model);
        }
        public IActionResult VerifyEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var exists = UserDL.EmailExists(model.Email);

                if (!exists)
                {
                    ModelState.AddModelError("", "Email Doesnt Exist!");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("ChangePassword", "Logs", new { username = model.Email });
                }
            }
            return View(model);
        }

        public IActionResult ChangePassword(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("VerifyEmail", "Logs");
            }
            var model = new ChangePasswordViewModel(username);

            return View(model);
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var exists = UserDL.EmailExists(model.Email);

                if (exists)
                {
                    var success = UserDL.UpdatePassword(model.Email, model.NewPassword);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Password changed successfully. Please log in with your credentials.";
                        return RedirectToAction("Login", "Logs");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while updating the password.");
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Email not found!");
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("", "Something went wrong. Please try again.");
                return View(model);
            }
        }

    }
}
