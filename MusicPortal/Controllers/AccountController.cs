using Microsoft.AspNetCore.Mvc;
using MusicPortal.Models;
using MusicPortal.Repositories;
using Microsoft.Extensions.Localization;

namespace MusicPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly IRepository _repository;
        private readonly IStringLocalizer<AccountController> _localizer;

        public AccountController(IRepository repository, IStringLocalizer<AccountController> localizer)
        {
            _repository = repository;
            _localizer = localizer;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (ModelState.IsValid && model.Username != null && model.Password != null)
            {
                var user = await _repository.GetUserByUsernameAsync(model.Username);
                if (user != null && user.Password == model.Password)
                {
                    if (!user.IsActive)
                    {
                        ViewBag.ErrorMessage = _localizer["AccountNotActive"];
                        return View(model);
                    }

                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("Username", user.Username ?? "");
                    HttpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString());

                    return RedirectToAction("Index", "Home");
                }

                ViewBag.ErrorMessage = _localizer["InvalidCredentials"];
                return View(model);
            }

            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (ModelState.IsValid && model.Username != null && model.Email != null && model.Password != null)
            {
                var existingUser = await _repository.GetUserByUsernameAsync(model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", _localizer["UsernameExists"]);
                    return View(model);
                }

                var existingEmail = await _repository.GetUserByEmailAsync(model.Email);
                if (existingEmail != null)
                {
                    ModelState.AddModelError("Email", _localizer["EmailExists"]);
                    return View(model);
                }

                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    Password = model.Password,
                    IsActive = false,
                    IsAdmin = false,
                    CreatedAt = DateTime.Now
                };

                await _repository.AddUserAsync(user);
                ViewBag.SuccessMessage = _localizer["RegistrationSuccess"];
                return View();
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}