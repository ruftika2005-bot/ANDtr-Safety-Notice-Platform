using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Data;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    [Authorize(Roles = "Employee")]
    public class ReviewReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int EmployeeId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Generate(int id)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == id &&
                    r.Employee_ID == EmployeeId);

            if (review == null)
                return NotFound();

            var notices = await _context.ReviewNotices
                .Include(rn => rn.Notice)
                .Include(rn => rn.ReviewGroup)
                .Where(rn => rn.Review_ID == id)
                .OrderBy(rn => rn.Display_Order)
                .ToListAsync();

            var groups = await _context.ReviewGroups
                .Where(g => g.Review_ID == id)
                .OrderBy(g => g.Display_Order)
                .ToListAsync();

            ViewBag.Groups = groups;

            return View("~/Views/ReviewReport/Generate.cshtml",
                (review, notices));
        }
    }
}