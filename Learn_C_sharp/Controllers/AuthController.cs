using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Data.Models;
using Shop.ViewModels;

namespace Shop.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDBContent appDBContent;
        private readonly IPasswordHasher<AppUser> passwordHasher;

        public AuthController(AppDBContent appDBContent, IPasswordHasher<AppUser> passwordHasher)
        {
            this.appDBContent = appDBContent;
            this.passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if(User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if(User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if(ModelState.IsValid)
            {
                var email = model.Email.Trim().ToLowerInvariant();
                var userExists = await appDBContent.AppUsers.AnyAsync(u => u.email == email);

                if(userExists)
                {
                    ModelState.AddModelError("", "Користувач з таким email вже існує.");
                    return View(model);
                }

                var user = new AppUser
                {
                    email = email,
                    createdAt = DateTime.UtcNow
                };

                user.passwordHash = passwordHasher.HashPassword(user, model.Password);

                appDBContent.AppUsers.Add(user);
                await appDBContent.SaveChangesAsync();

                await signInUser(user);
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if(User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if(ModelState.IsValid)
            {
                var email = model.Email.Trim().ToLowerInvariant();
                var user = await appDBContent.AppUsers.FirstOrDefaultAsync(u => u.email == email);

                if(user != null)
                {
                    var result = passwordHasher.VerifyHashedPassword(user, user.passwordHash, model.Password);
                    if(result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        await signInUser(user);

                        if(!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                        {
                            return Redirect(model.ReturnUrl);
                        }

                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Неправильний email або пароль.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private async Task signInUser(AppUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
                new Claim(ClaimTypes.Name, user.email),
                new Claim(ClaimTypes.Email, user.email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}
