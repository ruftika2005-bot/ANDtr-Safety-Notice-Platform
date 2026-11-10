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
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUpSubmit(
    string name,
    string email,
    string password,
    string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Message = "Passwords do not match.";
                return View("SignUp");
            }

            // Database registration will be added next.
            ViewBag.Message = "Sign Up form submitted successfully (testing only).";
            return View("SignUp");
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
