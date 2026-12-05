using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Models;
using ANDtr_Safety_Notice_Platform.Data;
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

        // Existing keyword search functionality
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

        // US02: View full medical device safety notice
        [HttpGet]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Details(int? id)
        {
            // Validate the notice ID
            if (!id.HasValue || id.Value <= 0)
            {
                return NotFound();
            }

            // Retrieve the selected notice
            var notice = await _context.Notices
                .AsNoTracking()
                .Include(n => n.ManufacturerDetails)
                .Include(n => n.EquipmentTypeDetails)
                .FirstOrDefaultAsync(n =>
                    n.Notice_ID == id.Value);

            // Handle notices that do not exist
            if (notice == null)
            {
                return NotFound();
            }

            // Display the full notice details
            return View(notice);
        }

        // US01: Compare medical device safety notices
        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> Compare(
            int? firstNoticeId,
            int? secondNoticeId)
        {
            // Load available notices
            var allNotices = await _context.Notices
                .AsNoTracking()
                .OrderBy(n => n.Title)
                .ToListAsync();

            ViewBag.AllNotices = allNotices;

            // Keep selected notice IDs
            ViewBag.FirstNoticeId = firstNoticeId;
            ViewBag.SecondNoticeId = secondNoticeId;

            // Validate incorrect input
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage =
                    "Invalid notice selection.";

                return View();
            }

            // Initially display the comparison page
            if (!firstNoticeId.HasValue &&
                !secondNoticeId.HasValue)
            {
                return View();
            }

            // Validate both selections
            if (!firstNoticeId.HasValue ||
                !secondNoticeId.HasValue)
            {
                ViewBag.ErrorMessage =
                    "Please select two notices to compare.";

                return View();
            }

            // Prevent comparing the same notice
            if (firstNoticeId.Value == secondNoticeId.Value)
            {
                ViewBag.ErrorMessage =
                    "Please select two different notices.";

                return View();
            }

            // Retrieve the first selected notice
            var firstNotice = allNotices.FirstOrDefault(
                n => n.Notice_ID == firstNoticeId.Value);

            // Retrieve the second selected notice
            var secondNotice = allNotices.FirstOrDefault(
                n => n.Notice_ID == secondNoticeId.Value);

            // Validate that both notices exist
            if (firstNotice == null || secondNotice == null)
            {
                ViewBag.ErrorMessage =
                    "One or both selected notices could not be found.";

                return View();
            }

            // Send selected notices to the view
            ViewBag.FirstNotice = firstNotice;
            ViewBag.SecondNotice = secondNotice;

            return View();
        }
    }
}