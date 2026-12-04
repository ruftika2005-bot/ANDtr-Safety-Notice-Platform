using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Data;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeCommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeCommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Identify the currently logged-in employee
        private async Task<int?> GetEmployeeId()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int employeeId))
            {
                return null;
            }

            bool validEmployee = await _context.Users.AnyAsync(u =>
                u.User_ID == employeeId &&
                u.Role == "Employee" &&
                u.IsActive);

            return validEmployee ? employeeId : null;
        }

        // Display shared findings and customer comments
        [HttpGet]
        public async Task<IActionResult> Index(int? id)
        {
            var employeeId = await GetEmployeeId();

            if (employeeId == null)
            {
                return Forbid();
            }

            // Retrieve only this employee's shared findings
            var findings = await _context.SharedFindings
                .Where(f => f.Shared_By_User_ID == employeeId)
                .OrderByDescending(f => f.Shared_At)
                .ToListAsync();

            var sharedNotices = await _context.SharedNotices
                .Include(sn => sn.ReviewNotice)
                .ThenInclude(rn => rn.Notice)
                .Where(sn =>
                    sn.SharedFinding.Shared_By_User_ID == employeeId)
                .ToListAsync();

            var allComments = await _context.Comments
                .Include(c => c.User)
                .Where(c =>
                    c.SharedFinding.Shared_By_User_ID == employeeId &&
                    c.User_ID == c.SharedFinding.Customer_ID &&
                    c.User.Role == "Customer")
                .OrderByDescending(c => c.Created_At)
                .ToListAsync();

            SharedFinding? selectedFinding;

            if (id.HasValue)
            {
                selectedFinding = findings.FirstOrDefault(f =>
                    f.Shared_Finding_ID == id.Value);

                if (selectedFinding == null)
                {
                    return NotFound();
                }
            }
            else
            {
                selectedFinding = findings.FirstOrDefault();
            }

            var selectedComments = allComments
                .Where(c =>
                    c.Shared_Finding_ID ==
                    selectedFinding?.Shared_Finding_ID)
                .ToList();

            ViewBag.SharedNotices = sharedNotices;
            ViewBag.AllComments = allComments;
            ViewBag.SelectedFinding = selectedFinding;
            ViewBag.SelectedComments = selectedComments;

            return View(findings);
        }

        // Save employee reply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostReply(
            int commentId, string? reply)
        {
            var employeeId = await GetEmployeeId();

            if (employeeId == null)
            {
                return Forbid();
            }

            var comment = await _context.Comments
                .Include(c => c.SharedFinding)
                .FirstOrDefaultAsync(c =>
                    c.Comment_ID == commentId &&
                    c.SharedFinding.Shared_By_User_ID == employeeId &&
                    c.User_ID == c.SharedFinding.Customer_ID &&
                    c.User.Role == "Customer");

            if (comment == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(reply) ||
                reply.Trim().Length > 1000)
            {
                TempData["ErrorMessage"] =
                    "Please enter a reply between 1 and 1000 characters.";

                return RedirectToAction("Index",
                    new { id = comment.Shared_Finding_ID });
            }

            comment.Employee_Reply = reply.Trim();
            comment.Replied_By = employeeId.Value;
            comment.Read_At ??= DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Reply posted successfully.";

            return RedirectToAction("Index",
                new { id = comment.Shared_Finding_ID });
        }

        // Update the analysis
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAnalysis(
            int findingId, string? analysis)
        {
            var employeeId = await GetEmployeeId();

            if (employeeId == null)
            {
                return Forbid();
            }

            var finding = await _context.SharedFindings
                .FirstOrDefaultAsync(f =>
                    f.Shared_Finding_ID == findingId &&
                    f.Shared_By_User_ID == employeeId);

            if (finding == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(analysis) ||
                analysis.Trim().Length > 4000)
            {
                TempData["ErrorMessage"] =
                    "Please enter analysis between 1 and 4000 characters.";

                return RedirectToAction("Index",
                    new { id = findingId });
            }

            finding.Analysis_Finding = analysis.Trim();

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Analysis updated successfully.";

            return RedirectToAction("Index",
                new { id = findingId });
        }
    }
}