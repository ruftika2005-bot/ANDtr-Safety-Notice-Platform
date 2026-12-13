using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Data;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeSharingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeSharingController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int EmployeeId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        // Display the sharing page
        [HttpGet]
        public async Task<IActionResult> Index(int reviewId)
        {
            // Verify that the review belongs to this employee
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == reviewId &&
                    r.Employee_ID == EmployeeId);

            if (review == null)
                return NotFound();

            // Retrieve notices belonging to the review
            var notices = await _context.ReviewNotices
                .Include(rn => rn.Notice)
                .Where(rn => rn.Review_ID == reviewId)
                .ToListAsync();

            // Retrieve active customers
            var customers = await _context.Users
                .Where(u =>
                    u.Role == "Customer" &&
                    u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            ViewBag.Review = review;
            ViewBag.Customers = customers;

            return View(notices);
        }
        // US11 - Share selected notices with a specific customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Share(
    int reviewId,
    int customerId,
    int[] reviewNoticeIds,
    int[]? includeEmployeeNoteIds)
        {
            // Verify that the review belongs to this employee
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == reviewId &&
                    r.Employee_ID == EmployeeId);

            if (review == null)
                return NotFound();

            // Validate customer
            var customer = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.User_ID == customerId &&
                    u.Role == "Customer" &&
                    u.IsActive);

            if (customer == null)
            {
                TempData["Error"] = "Invalid customer selected.";

                return RedirectToAction(nameof(Index),
                    new { reviewId });
            }

            // Validate selected notices
            if (reviewNoticeIds == null ||
                reviewNoticeIds.Length == 0)
            {
                TempData["Error"] =
                    "Please select at least one notice.";

                return RedirectToAction(nameof(Index),
                    new { reviewId });
            }

            // Retrieve only notices belonging to this review
            var selectedNotices = await _context.ReviewNotices
                .Where(rn =>
                    rn.Review_ID == reviewId &&
                    reviewNoticeIds.Contains(rn.Review_Notice_ID))
                .ToListAsync();

            if (selectedNotices.Count !=
                reviewNoticeIds.Distinct().Count())
            {
                return BadRequest(
                    "One or more selected notices are invalid.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Reuse an existing sharing record for this
                // employee, review and customer if available
                var sharedFinding = await _context.SharedFindings
                    .FirstOrDefaultAsync(sf =>
                        sf.Review_ID == reviewId &&
                        sf.Customer_ID == customerId &&
                        sf.Shared_By_User_ID == EmployeeId);

                if (sharedFinding == null)
                {
                    sharedFinding = new SharedFinding
                    {
                        Review_ID = reviewId,
                        Customer_ID = customerId,
                        Shared_By_User_ID = EmployeeId,
                        Shared_At = DateTime.UtcNow,
                        Finding_Title = review.Title,
                        Analysis_Finding = ""
                    };

                    _context.SharedFindings.Add(sharedFinding);

                    await _context.SaveChangesAsync();
                }

                // Retrieve notices already shared with this customer
                // Identify notices whose employee notes should be shared
                var selectedNoteIds = (includeEmployeeNoteIds ?? Array.Empty<int>())
                    .ToHashSet();

                // Retrieve notices already shared with this customer
                var existingNoticeIds = await _context.SharedNotices
                    .Where(sn =>
                        sn.Shared_Finding_ID == sharedFinding.Shared_Finding_ID)
                    .Select(sn => sn.Review_Notice_ID)
                    .ToListAsync();

                foreach (var notice in selectedNotices)
                {
                    bool includeEmployeeNote =
                        selectedNoteIds.Contains(notice.Review_Notice_ID);

                    var existingSharedNotice = await _context.SharedNotices
                        .FirstOrDefaultAsync(sn =>
                            sn.Shared_Finding_ID == sharedFinding.Shared_Finding_ID &&
                            sn.Review_Notice_ID == notice.Review_Notice_ID);

                    if (existingSharedNotice == null)
                    {
                        _context.SharedNotices.Add(new SharedNotice
                        {
                            Shared_Finding_ID = sharedFinding.Shared_Finding_ID,
                            Review_Notice_ID = notice.Review_Notice_ID,
                            Include_Employee_Note = includeEmployeeNote
                        });
                    }
                    else
                    {
                        existingSharedNotice.Include_Employee_Note =
                            includeEmployeeNote;
                    }

                    notice.Is_Shared = true;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] =
                    $"Successfully shared {selectedNotices.Count} selected notice(s) with {customer.FullName}.";

                return RedirectToAction(nameof(Index),
                    new { reviewId });
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Unable to share notices. Please try again.";

                return RedirectToAction(nameof(Index),
                    new { reviewId });
            }
        }
    }
}