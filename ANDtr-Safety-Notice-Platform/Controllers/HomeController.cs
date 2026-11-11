using ANDtr_Safety_Notice_Platform.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login(string role)
        {
            if (role != "Employee" && role != "Customer")
            {
                return RedirectToAction("Index");
            }

            ViewBag.Role = role;

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginSubmit(
            string role,
            string email,
            string password)
        {
            // Employee Login belongs to another team member.
            // Do not authenticate employees through this method yet.
            if (role != "Customer")
            {
                return BadRequest("Employee login is not implemented here.");
            }

            email = email?.Trim() ?? "";

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == email &&
                    u.Role == "Customer" &&
                    u.IsActive);

            if (user == null)
            {
                ViewBag.Role = "Customer";
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View("Login");
            }

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.Password_Hash,
                password ?? "");

            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.Role = "Customer";
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View("Login");
            }

            // Create the authenticated customer identity
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.User_ID.ToString()),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, "Customer")
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);
            
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // Redirect authenticated customer to Customer Dashboard
            return RedirectToAction("Dashboard", "Customer");
        }

        public IActionResult SignUp()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
