
using System;
using System.Collections.Generic;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class SharedFindingViewModel
    {
        public int Id { get; set; }
        public int SharedFindingId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Severity { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string? EmployeeNote { get; set; }

        public List<EmployeeCommentViewModel> EmployeeComments { get; set; } = new();
        public List<CustomerCommentViewModel> CustomerComments { get; set; } = new();
        
    }

    public class EmployeeCommentViewModel
    {
        public string AuthorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public class CustomerCommentViewModel
    {

        public DateTime CreatedAt { get; set; }
        public string Text { get; set; } = string.Empty;

        public string? EmployeeReply { get; set; }
    }

    public class CustomerDashboardViewModel
    {
        public List<SharedFindingViewModel> Notices { get; set; } = new();
        public SharedFindingViewModel? SelectedNotice { get; set; }
    }
}

