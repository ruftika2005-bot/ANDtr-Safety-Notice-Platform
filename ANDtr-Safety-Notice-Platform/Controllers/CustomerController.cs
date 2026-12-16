using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Data;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(int? id, int? sharedFindingId)
        {
            // Identify the logged-in customer
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int customerId))
            {
                return Unauthorized();
            }

            // Retrieve notices shared with this customer only
            var sharedNotices = await _context.SharedNotices
                .Where(sn =>
                    sn.SharedFinding.Customer_ID == customerId)
                .Include(sn => sn.SharedFinding)
                .Include(sn => sn.ReviewNotice)
                    .ThenInclude(rn => rn.Notice)
                .ToListAsync();

            var model = new CustomerDashboardViewModel();

            // Prepare shared notice information
            foreach (var shared in sharedNotices)
            {
                var notice = shared.ReviewNotice.Notice;

                model.Notices.Add(new SharedFindingViewModel
                {
                    Id = shared.Review_Notice_ID,
                    Title = notice.Title,
                    SharedFindingId = shared.Shared_Finding_ID,
                    Manufacturer = notice.Manufacturer,
                    Date = notice.DatePublished,
                    Severity = notice.Severity,
                    DeviceType = notice.EquipmentType,
                    Summary = notice.Summary,
                    EmployeeNote = shared.Include_Employee_Note
                         ? shared.ReviewNotice.Employee_Note
                         : null
                });
            }

            // Select the requested notice
            if (id.HasValue && sharedFindingId.HasValue)
            {
                model.SelectedNotice = model.Notices
                    .FirstOrDefault(n =>
                        n.Id == id.Value &&
                        n.SharedFindingId == sharedFindingId.Value);

                if (model.SelectedNotice == null)
                {
                    return NotFound();
                }
            }
            else if (id.HasValue || sharedFindingId.HasValue)
            {
                return BadRequest();
            }
            else
            {
                model.SelectedNotice =
                    model.Notices.FirstOrDefault();
            }
            // Retrieve previous customer comments
            if (model.SelectedNotice != null)
            {
                var findingId = model.SelectedNotice.SharedFindingId;

                // Retrieve shared employee comments
                model.SelectedNotice.EmployeeComments =
                    await _context.Comments
                        .Where(c =>
                            c.Shared_Finding_ID == findingId &&
                            c.User.Role == "Employee")
                        .OrderByDescending(c => c.Created_At)
                        .Select(c => new EmployeeCommentViewModel
                        {
                            AuthorName = c.User.FullName,
                            Text = c.Text,
                            CreatedAt = c.Created_At
                        })
                        .ToListAsync();

                model.SelectedNotice.CustomerComments =
                    await _context.Comments
                        .Where(c =>
                            c.Shared_Finding_ID == findingId &&
                            c.User_ID == customerId)
                        .OrderByDescending(c => c.Created_At)
                        .Select(c => new CustomerCommentViewModel
                        {
                            Text = c.Text,
                            CreatedAt = c.Created_At,
                            EmployeeReply = c.Employee_Reply
                        })
                        .ToListAsync();
            }
            return View(model);
     
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostComment(
    int noticeId,
    int sharedFindingId,
    string commentText)
        {
            // Identify the logged-in customer
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int customerId))
            {
                return Unauthorized();
            }

            // Verify that the notice is shared with this customer
            bool hasAccess = await _context.SharedNotices
                .AnyAsync(sn =>
                    sn.Shared_Finding_ID == sharedFindingId &&
                    sn.Review_Notice_ID == noticeId &&
                    sn.SharedFinding.Customer_ID == customerId);

            if (!hasAccess)
            {
                return NotFound();
            }

            // Validate comment
            commentText = commentText?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(commentText) ||
                commentText.Length > 2000)
            {
                TempData["CommentError"] =
                    "Please enter a valid comment of up to 2000 characters.";

                return RedirectToAction("Dashboard",
                    new { id = noticeId, sharedFindingId });
            }

            // Create customer comment
            var comment = new Comment
            {
                Shared_Finding_ID = sharedFindingId,
                User_ID = customerId,
                Text = commentText,
                Created_At = DateTime.UtcNow
            };

            // Save comment to database
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Dashboard",
                new { id = noticeId, sharedFindingId });
        }

    }


}