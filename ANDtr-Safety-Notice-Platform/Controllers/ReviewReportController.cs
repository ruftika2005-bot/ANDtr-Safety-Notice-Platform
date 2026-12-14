using ANDtr_Safety_Notice_Platform.Data;
using ANDtr_Safety_Notice_Platform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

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

            var model = new ReviewReportViewModel
            {
                Review = review,
                Notices = notices
            };

            return View("~/Views/ReviewReport/Generate.cshtml", model);
        }
        [HttpGet]
        public async Task<IActionResult> DownloadPdf(int id)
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

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text("ANDtr Medical Device Safety Report")
                        .Bold()
                        .FontSize(20)
                        .FontColor(Colors.Blue.Medium);

                    page.Content().Column(column =>
                    {
                        column.Spacing(12);

                        column.Item().Text(review.Title)
                            .Bold().FontSize(16);

                        column.Item().Text($"Description: {review.Description}");
                        column.Item().Text($"Generated: {DateTime.Now:dd MMMM yyyy}");
                        column.Item().Text($"Status: {review.Status}");
                        column.Item().Text($"Total findings: {notices.Count}");

                        column.Item().PaddingTop(10)
                            .Text("Review Findings")
                            .Bold().FontSize(15);

                        int count = 1;

                        foreach (var item in notices)
                        {
                            column.Item().Border(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(10)
                                .Column(details =>
                                {
                                    details.Spacing(5);

                                    details.Item().Text(
                                        $"{count}. {item.Notice.Title}")
                                        .Bold().FontSize(13);

                                    details.Item().Text(
                                        $"Manufacturer: {item.Notice.Manufacturer}");

                                    details.Item().Text(
                                        $"Equipment Type: {item.Notice.EquipmentType}");

                                    details.Item().Text(
                                        $"Severity: {item.Notice.Severity}");

                                    details.Item().Text(
                                        $"Notice Reference: {item.Notice.Notice_Reference}");

                                    details.Item().Text(
                                        $"Summary: {item.Notice.Summary}");

                                    details.Item().Text(
                                        $"Description: {item.Notice.Description}");

                                    details.Item().Text(
                                        $"Hazard / Risk: {item.Notice.HazardRisk}");

                                    details.Item().Text(
                                        $"Recommended Action: {item.Notice.RecommendedAction}");

                                    details.Item().Text(
                                        $"Priority: {item.Priority}");

                                    details.Item().Text(
                                        $"Group: {item.ReviewGroup?.Group_Name ?? "Ungrouped"}");

                                    var employeeNote = string.IsNullOrWhiteSpace(item.Employee_Note)
    ? "No employee note provided."
    : item.Employee_Note;

                                    var analysisFinding = string.IsNullOrWhiteSpace(item.Analysis_Finding)
                                        ? "No analysis finding provided."
                                        : item.Analysis_Finding;

                                    details.Item().Text("Employee Note: " + employeeNote);

                                    details.Item().Text("Analysis Finding: " + analysisFinding);
                                });

                            count++;
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("ANDtr Medical Device Safety & Recall Notice Platform");
                });
            }).GeneratePdf();

            return File(
                pdf,
                "application/pdf",
                $"Review_Report_{id}.pdf");
        }
    }
}