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
            string organiseBy = "Groups",
            int page = 1)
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

            // Search notices
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                notices = notices.Where(n =>
                    n.Title.Contains(keyword) ||
                    n.Summary.Contains(keyword) ||
                    n.Manufacturer.Contains(keyword));
            }

            // Filter by equipment type
            if (!string.IsNullOrWhiteSpace(equipment))
            {
                notices = notices.Where(n =>
                    n.EquipmentType == equipment);
            }

            // Filter by severity
            if (!string.IsNullOrWhiteSpace(severity))
            {
                notices = notices.Where(n =>
                    n.Severity == severity);
            }

            var selectedIds = model.SelectedNotices
                .Select(n => n.Notice_ID)
                .ToList();

            // ==========================================
            // US7 - AVAILABLE NOTICES PAGINATION
            // ==========================================

            var availableQuery = notices
                .Where(n =>
                    !selectedIds.Contains(n.Notice_ID));

            int pageSize = 5;

            model.TotalNotices =
                await availableQuery.CountAsync();

            model.PageSize = pageSize;

            model.TotalPages = (int)Math.Ceiling(
                model.TotalNotices / (double)pageSize);

            page = Math.Clamp(
                page,
                1,
                Math.Max(1, model.TotalPages));

            model.CurrentPage = page;

            model.AvailableNotices = await availableQuery
                .OrderByDescending(n => n.DatePublished)
                .ThenBy(n => n.Notice_ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(model);
        }

        // ==========================================
        // US7 - CREATE REVIEW AND SELECT NOTICES
        // ==========================================

        // US7 - Create new review
        [HttpPost]
        public async Task<IActionResult> Create(
            string title,
            string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] =
                    "Enter a review title.";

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

            if (noticeIds == null || noticeIds.Length == 0)
            {
                TempData["Error"] =
                    "Please select at least one notice.";

                return RedirectToAction(nameof(Index),
                    new { id = reviewId });
            }

            var existingIds = await _context.ReviewNotices
                .Where(rn => rn.Review_ID == reviewId)
                .Select(rn => rn.Notice_ID)
                .ToListAsync();

            var validIds = await _context.Notices
                .Where(n =>
                    noticeIds.Contains(n.Notice_ID))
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

            TempData["Success"] =
                "Selected notices added to review.";

            return RedirectToAction(nameof(Index),
                new { id = reviewId });
        }

        // ==========================================
        // US8 - ORGANISE BY GROUPS AND PRIORITY
        // ==========================================

        // US8 - Create new group
        [HttpPost]
        public async Task<IActionResult> CreateGroup(
            int reviewId,
            string groupName)
        {
            var review = await OwnedReviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == reviewId);

            if (review == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(groupName))
            {
                TempData["Error"] =
                    "Please enter a group name.";

                return RedirectToAction(nameof(Index),
                    new { id = reviewId });
            }

            var name = groupName.Trim();

            bool exists = await _context.ReviewGroups
                .AnyAsync(g =>
                    g.Review_ID == reviewId &&
                    g.Group_Name == name);

            if (exists ||
                name.Equals("Ungrouped",
                    StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] =
                    "This group name is already used or reserved.";

                return RedirectToAction(nameof(Index),
                    new { id = reviewId });
            }

            var lastOrder = await _context.ReviewGroups
                .Where(g => g.Review_ID == reviewId)
                .MaxAsync(g => (int?)g.Display_Order) ?? 0;

            var group = new ReviewGroup
            {
                Review_ID = reviewId,
                Group_Name = name,
                Display_Order = lastOrder + 1
            };

            _context.ReviewGroups.Add(group);

            review.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "New group created successfully.";

            return RedirectToAction(nameof(Index),
                new { id = reviewId });
        }

        // US8 - Update notice group and priority
        [HttpPost]
        public async Task<IActionResult> UpdateNotice(
            int reviewNoticeId,
            int? groupId,
            string priority,
            string organiseBy = "Groups")
        {
            var item = await _context.ReviewNotices
                .Include(rn => rn.Review)
                .FirstOrDefaultAsync(rn =>
                    rn.Review_Notice_ID == reviewNoticeId &&
                    rn.Review.Employee_ID == EmployeeId);

            if (item == null)
                return NotFound();

            var allowedPriorities = new[]
            {
                "Low",
                "Medium",
                "High",
                "Critical"
            };

            if (!allowedPriorities.Contains(priority))
            {
                TempData["Error"] =
                    "Invalid priority level.";

                return RedirectToAction(nameof(Index),
                    new
                    {
                        id = item.Review_ID,
                        organiseBy
                    });
            }

            if (groupId.HasValue)
            {
                bool validGroup = await _context.ReviewGroups
                    .AnyAsync(g =>
                        g.Group_ID == groupId.Value &&
                        g.Review_ID == item.Review_ID);

                if (!validGroup)
                {
                    TempData["Error"] =
                        "Invalid review group.";

                    return RedirectToAction(nameof(Index),
                        new
                        {
                            id = item.Review_ID,
                            organiseBy
                        });
                }
            }

            item.Group_ID = groupId;
            item.Priority = priority;

            item.Review.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Notice group and priority updated.";

            return RedirectToAction(nameof(Index),
                new
                {
                    id = item.Review_ID,
                    organiseBy
                });
        }

        // US8 - Rename existing group
        [HttpPost]
        public async Task<IActionResult> RenameGroup(
            int groupId,
            string groupName)
        {
            var group = await _context.ReviewGroups
                .Include(g => g.Review)
                .FirstOrDefaultAsync(g =>
                    g.Group_ID == groupId &&
                    g.Review.Employee_ID == EmployeeId);

            if (group == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(groupName))
            {
                TempData["Error"] =
                    "Please enter a group name.";

                return RedirectToAction(nameof(Index),
                    new { id = group.Review_ID });
            }

            var name = groupName.Trim();

            bool exists = await _context.ReviewGroups
                .AnyAsync(g =>
                    g.Review_ID == group.Review_ID &&
                    g.Group_ID != groupId &&
                    g.Group_Name == name);

            if (exists ||
                name.Equals("Ungrouped",
                    StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] =
                    "This group name is already used or reserved.";

                return RedirectToAction(nameof(Index),
                    new { id = group.Review_ID });
            }

            group.Group_Name = name;
            group.Review.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Group renamed successfully.";

            return RedirectToAction(nameof(Index),
                new { id = group.Review_ID });
        }

        // US8 - Remove notice from review
        [HttpPost]
        public async Task<IActionResult> RemoveNotice(
            int reviewNoticeId,
            string organiseBy = "Groups")
        {
            var item = await _context.ReviewNotices
                .Include(rn => rn.Review)
                .FirstOrDefaultAsync(rn =>
                    rn.Review_Notice_ID == reviewNoticeId &&
                    rn.Review.Employee_ID == EmployeeId);

            if (item == null)
                return NotFound();

            var reviewId = item.Review_ID;

            bool shared = await _context.SharedNotices
                .AnyAsync(sn =>
                    sn.Review_Notice_ID == reviewNoticeId);

            if (shared || item.Is_Shared)
            {
                TempData["Error"] =
                    "A shared notice cannot be removed.";

                return RedirectToAction(nameof(Index),
                    new
                    {
                        id = reviewId,
                        organiseBy
                    });
            }

            item.Review.Updated_At = DateTime.UtcNow;

            _context.ReviewNotices.Remove(item);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Notice removed from review.";

            return RedirectToAction(nameof(Index),
                new
                {
                    id = reviewId,
                    organiseBy
                });
        }

        // ==========================================
        // US9 - SAVE AND REOPEN REVIEWS
        // ==========================================

        // US9 - Save review
        [HttpPost]
        public async Task<IActionResult> SaveReview(
            int reviewId,
            string title,
            string? description,
            string organiseBy = "Groups")
        {
            var review = await OwnedReviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == reviewId);

            if (review == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] =
                    "Review title is required.";

                return RedirectToAction(nameof(Index),
                    new
                    {
                        id = reviewId,
                        organiseBy
                    });
            }

            review.Title = title.Trim();
            review.Description = description ?? "";
            review.Status = "Saved";
            review.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Review saved successfully.";

            return RedirectToAction(nameof(Index),
                new
                {
                    id = reviewId,
                    organiseBy
                });
        }

        // US9 - Reopen an existing review
        [HttpGet]
        public async Task<IActionResult> ReopenReview(
            int id)
        {
            var review = await OwnedReviews
                .FirstOrDefaultAsync(r =>
                    r.Review_ID == id);

            if (review == null)
                return NotFound();

            return RedirectToAction(nameof(Index),
                new { id = review.Review_ID });
        }
    }
}