using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ANDtr_Safety_Notice_Platform.Data;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    [Authorize(Roles = "Employee")]
    [AutoValidateAntiforgeryToken]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int EmployeeId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        private IQueryable<Review> OwnedReviews =>
            _context.Reviews.Where(
                r => r.Employee_ID == EmployeeId);

        // Display Review Workspace
        [HttpGet]
        public async Task<IActionResult> Index(
            int? id,
            string? keyword,
            string? equipment,
            string? severity,
            string organiseBy = "Groups")
        {
            var savedReviews = await OwnedReviews
                .OrderByDescending(r => r.Updated_At)
                .ToListAsync();

            var review = id.HasValue
                ? savedReviews.FirstOrDefault(
                    r => r.Review_ID == id.Value)
                : savedReviews.FirstOrDefault();

            if (id.HasValue && review == null)
                return NotFound();

            var model = new ReviewWorkspaceViewModel
            {
                CurrentReview = review,
                SavedReviews = savedReviews,
                Keyword = keyword,
                Equipment = equipment,
                Severity = severity,
                OrganiseBy = organiseBy
            };

            if (review != null)
            {
                model.SelectedNotices =
                    await _context.ReviewNotices
                    .Include(rn => rn.Notice)
                    .Include(rn => rn.ReviewGroup)
                    .Where(rn =>
                        rn.Review_ID == review.Review_ID)
                    .ToListAsync();

                model.Groups =
                    await _context.ReviewGroups
                    .Where(g =>
                        g.Review_ID == review.Review_ID)
                    .OrderBy(g => g.Display_Order)
                    .ToListAsync();
            }

            var notices = _context.Notices.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                notices = notices.Where(n =>
                    n.Title.Contains(keyword) ||
                    n.Summary.Contains(keyword) ||
                    n.Manufacturer.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(equipment))
            {
                notices = notices.Where(n =>
                    n.EquipmentType == equipment);
            }

            if (!string.IsNullOrWhiteSpace(severity))
            {
                notices = notices.Where(n =>
                    n.Severity == severity);
            }

            var selectedIds = model.SelectedNotices
                .Select(n => n.Notice_ID)
                .ToList();

            model.AvailableNotices = await notices
                .Where(n => !selectedIds.Contains(n.Notice_ID))
                .OrderByDescending(n => n.DatePublished)
                .ToListAsync();

            return View(model);
        }

        // US7 - Create new review
        [HttpPost]
        public async Task<IActionResult> Create(
            string title,
            string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "Enter a review title.";
                return RedirectToAction(nameof(Index));
            }

            var review = new Review
            {
                Title = title.Trim(),
                Description = description ?? "",
                Employee_ID = EmployeeId,
                Status = "Draft",
                Created_At = DateTime.UtcNow,
                Updated_At = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index),
                new { id = review.Review_ID });
        }

        // US7 - Add selected notices
        [HttpPost]
        public async Task<IActionResult> AddNotices(
            int reviewId,
            int[] noticeIds)
        {
            var review = await OwnedReviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == reviewId);

            if (review == null)
                return NotFound();

            var existingIds = await _context.ReviewNotices
                .Where(rn => rn.Review_ID == reviewId)
                .Select(rn => rn.Notice_ID)
                .ToListAsync();

            var validIds = await _context.Notices
                .Where(n => noticeIds.Contains(n.Notice_ID))
                .Select(n => n.Notice_ID)
                .ToListAsync();

            foreach (var noticeId in validIds.Except(existingIds))
            {
                _context.ReviewNotices.Add(new ReviewNotice
                {
                    Review_ID = reviewId,
                    Notice_ID = noticeId,
                    Priority = "Medium",
                    Added_At = DateTime.UtcNow
                });
            }

            review.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index),
                new { id = reviewId });
        }
    }
}