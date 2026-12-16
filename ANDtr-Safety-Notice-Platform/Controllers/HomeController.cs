using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using ANDtr_Safety_Notice_Platform.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ANDtr_Safety_Notice_Platform.Data;
using Microsoft.EntityFrameworkCore;



namespace ANDtr_Safety_Notice_Platform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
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
            email = email?.Trim() ?? "";

            // Validate selected role
            if (role != "Employee" && role != "Customer")
            {
                return BadRequest("Invalid login role.");
            }

            // Find the user in the database
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == email &&
                    u.Role == role &&
                    u.IsActive);

            if (user == null)
            {
                ViewBag.Role = role;
                ViewBag.ErrorMessage = "Invalid email or password.";

                return View("Login");
            }

            // Verify password
            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.Password_Hash,
                password ?? "");

            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.Role = role;
                ViewBag.ErrorMessage = "Invalid email or password.";

                return View("Login");
            }

            // Create authenticated user identity
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier,
            user.User_ID.ToString()),

        new Claim(ClaimTypes.Name, user.FullName),

        new Claim(ClaimTypes.Email, user.Email),

        new Claim(ClaimTypes.Role, user.Role)
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // Redirect Employee
            if (user.Role == "Employee")
            {
                return RedirectToAction("Index", "Notices");
            }

            // Redirect Customer
            return RedirectToAction("Dashboard", "Customer");
        }


        public IActionResult SignUp()
        {
            return View();
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUpSubmit(
    string name,
    string email,
    string password,
    string confirmPassword)
        {
            name = name?.Trim() ?? "";
            email = email?.Trim() ?? "";

            // Check required fields
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Message = "Please fill in all fields.";
                return View("SignUp");
            }

            // Validate email format
            if (!System.Net.Mail.MailAddress.TryCreate(email, out var address) ||
                !string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Message = "Please enter a valid email address.";
                return View("SignUp");
            }

            // Check matching passwords
            if (password != confirmPassword)
            {
                ViewBag.Message = "Passwords do not match.";
                return View("SignUp");
            }

            // Validate password strength
            if (password.Length < 8 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit) ||
                !password.Any(c => !char.IsLetterOrDigit(c)))
            {
                ViewBag.Message =
                    "Password must contain at least 8 characters, uppercase, lowercase, number and special character.";

                return View("SignUp");
            }

            // Check whether email is already registered
            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (emailExists)
            {
                ViewBag.Message = "This email is already registered.";
                return View("SignUp");
            }

            // Create customer account
            var user = new User
            {
                FullName = name,
                Email = email,
                Role = "Customer",
                Created_At = DateTime.UtcNow,
                IsActive = true
            };

            // Securely hash password
            var passwordHasher = new PasswordHasher<User>();

            user.Password_Hash = passwordHasher.HashPassword(user, password);

            // Save customer to database
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Account created successfully. Please log in.";

            return RedirectToAction("Login", new { role = "Customer" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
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
