namespace ANDtr_Safety_Notice_Platform.Models
{
    public class ReviewWorkspaceViewModel
    {
        public Review? CurrentReview { get; set; }

        public List<Review> SavedReviews { get; set; }
            = new();

        public List<Notice> AvailableNotices { get; set; }
            = new();

        public List<ReviewNotice> SelectedNotices { get; set; }
            = new();

        public List<ReviewGroup> Groups { get; set; }
            = new();

        public string? Keyword { get; set; }

        public string? Equipment { get; set; }

        public string? Severity { get; set; }

        public string OrganiseBy { get; set; }
            = "Groups";

        

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 5;

        public int TotalPages { get; set; }

        public int TotalNotices { get; set; }
    }
}