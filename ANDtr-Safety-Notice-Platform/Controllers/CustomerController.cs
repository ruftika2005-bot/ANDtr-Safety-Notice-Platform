
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        public IActionResult Dashboard(int? id)
        {
            // Temporary empty dashboard.
            // Database information will be added later.
            var model = new CustomerDashboardViewModel();

            return View(model);
        }
    }
}

