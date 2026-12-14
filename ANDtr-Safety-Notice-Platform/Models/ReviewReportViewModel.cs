using System.Collections.Generic;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class ReviewReportViewModel
    {
        public Review Review { get; set; } = null!;
        public List<ReviewNotice> Notices { get; set; } = new();
    }
}