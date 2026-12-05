
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Models;
using ANDtr_Safety_Notice_Platform.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ANDtr_Safety_Notice_Platform.Controllers
{
    public class NoticesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NoticesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // US01: Search notices
        // US06: Filter and sort notices
        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? manufacturerId,
            int? equipmentTypeId,
            string? severity,
            DateTime? fromDate,
            DateTime? toDate,
            string? sortOrder)
        {
            var notices = _context.Notices
                .AsNoTracking()
                .AsQueryable();

            // Search by keyword
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string term = keyword.Trim();

                notices = notices.Where(n =>
                    n.Title.Contains(term) ||
                    n.Summary.Contains(term) ||
                    n.Description.Contains(term) ||
                    n.Manufacturer.Contains(term) ||
                    n.EquipmentType.Contains(term));
            }

            // US06: Manufacturer filter
            if (manufacturerId.HasValue)
            {
                notices = notices.Where(n =>
                    n.Manufacturer_ID == manufacturerId.Value);
            }

            // US06: Equipment type filter
            if (equipmentTypeId.HasValue)
            {
                notices = notices.Where(n =>
                    n.EquipmentType_ID == equipmentTypeId.Value);
            }

            // US06: Severity filter
            if (!string.IsNullOrWhiteSpace(severity))
            {
                notices = notices.Where(n =>
                    n.Severity == severity);
            }

            // US06: Starting date filter
            if (fromDate.HasValue)
            {
                DateTime startDate = fromDate.Value.Date;

                notices = notices.Where(n =>
                    n.DatePublished >= startDate);
            }

            // US06: Ending date filter
            if (toDate.HasValue)
            {
                DateTime endDate = toDate.Value.Date.AddDays(1);

                notices = notices.Where(n =>
                    n.DatePublished < endDate);
            }

            // US06: Sort notices
            switch (sortOrder)
            {
                case "oldest":
                    notices = notices.OrderBy(n =>
                        n.DatePublished);
                    break;

                case "severity":
                    notices = notices
                        .OrderBy(n =>
                            n.Severity == "Critical" ? 0 :
                            n.Severity == "High" ? 1 :
                            n.Severity == "Medium" ? 2 : 3)
                        .ThenByDescending(n => n.DatePublished);
                    break;

                case "manufacturer":
                    notices = notices
                        .OrderBy(n => n.Manufacturer)
                        .ThenByDescending(n => n.DatePublished);
                    break;

                default:
                    notices = notices.OrderByDescending(n =>
                        n.DatePublished);
                    break;
            }

            // Store selected filters for the view
            ViewBag.Keyword = keyword;
            ViewBag.ManufacturerId = manufacturerId;
            ViewBag.EquipmentTypeId = equipmentTypeId;
            ViewBag.Severity = severity;
            ViewBag.FromDate =
                fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate =
                toDate?.ToString("yyyy-MM-dd");
            ViewBag.SortOrder = sortOrder ?? "newest";

            // Load manufacturer dropdown options
            ViewBag.Manufacturers = await _context.Manufacturers
                .AsNoTracking()
                .OrderBy(m => m.Manufacturer_Name)
                .ToListAsync();

            // Load equipment type dropdown options
            ViewBag.EquipmentTypes = await _context.EquipmentTypes
                .AsNoTracking()
                .OrderBy(e => e.Type_Name)
                .ToListAsync();

            // Return filtered results
            var results = await notices.ToListAsync();

            return View(results);
        }

        // US03: Display comments and analysis page
        [HttpGet]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Review(int id)
        {
            // Identify the logged-in employee
            var employeeIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Forbid();
            }

            bool activeEmployee = await _context.Users
                .AnyAsync(u => u.User_ID == employeeId &&
                               u.Role == "Employee" &&
                               u.IsActive);

            if (!activeEmployee)
            {
                return Forbid();
            }

            // Find the selected notice
            var notice = await _context.Notices
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.Notice_ID == id);

            if (notice == null)
            {
                return NotFound();
            }

            // Load the employee's previously saved findings
            ViewBag.SavedFindings = await _context.ReviewNotices
                .AsNoTracking()
                .Include(rn => rn.Review)
                .Where(rn =>
                    rn.Notice_ID == id &&
                    rn.Review.Employee_ID == employeeId)
                .OrderByDescending(rn => rn.Added_At)
                .ToListAsync();

            return View(notice);
        }

        // US03: Save employee comments and analysis
        [HttpPost]
        [Authorize(Roles = "Employee")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAnalysis(
            int noticeId,
            string? reviewTitle,
            string? employeeNote,
            string? analysisFinding,
            string? priority)
        {
            // Identify the logged-in employee
            var employeeIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Forbid();
            }

            bool activeEmployee = await _context.Users
                .AnyAsync(u => u.User_ID == employeeId &&
                               u.Role == "Employee" &&
                               u.IsActive);

            if (!activeEmployee)
            {
                return Forbid();
            }

            // Validate the selected notice
            bool noticeExists = await _context.Notices
                .AnyAsync(n => n.Notice_ID == noticeId);

            if (!noticeExists)
            {
                return NotFound();
            }

            // Validate required fields
            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(reviewTitle) ||
                string.IsNullOrWhiteSpace(employeeNote) ||
                string.IsNullOrWhiteSpace(analysisFinding))
            {
                TempData["ErrorMessage"] =
                    "Please complete all required fields.";

                return RedirectToAction(
                    nameof(Review), new { id = noticeId });
            }

            // Validate priority
            if (priority != "Low" &&
                priority != "Medium" &&
                priority != "High")
            {
                TempData["ErrorMessage"] =
                    "Please select a valid priority.";

                return RedirectToAction(
                    nameof(Review), new { id = noticeId });
            }

            // Create the employee's review
            var review = new Review
            {
                Title = reviewTitle.Trim(),
                Description = string.Empty,
                Status = "Saved",
                Employee_ID = employeeId,
                Created_At = DateTime.UtcNow,
                Updated_At = DateTime.UtcNow
            };

            // Create comments and analysis for the notice
            var reviewNotice = new ReviewNotice
            {
                Review = review,
                Notice_ID = noticeId,
                Employee_Note = employeeNote.Trim(),
                Analysis_Finding = analysisFinding.Trim(),
                Priority = priority,
                Added_At = DateTime.UtcNow,
                Display_Order = 0,
                Is_Shared = false
            };

            // Save both related records
            _context.ReviewNotices.Add(reviewNotice);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Comments and analysis saved successfully.";

            return RedirectToAction(
                nameof(Review), new { id = noticeId });
        }
    }
}
