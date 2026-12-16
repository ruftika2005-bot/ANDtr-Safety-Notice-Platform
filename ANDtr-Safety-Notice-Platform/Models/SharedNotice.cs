using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ANDtr_Safety_Notice_Platform.Models
{
    [PrimaryKey(nameof(Shared_Finding_ID), nameof(Review_Notice_ID))]
    public class SharedNotice
    {
        // Composite primary key and foreign keys
        public int Shared_Finding_ID { get; set; }

        public int Review_Notice_ID { get; set; }

        // US11 - Controls whether employee notes are shared
        public bool Include_Employee_Note { get; set; } = false;

        // Navigation properties
        [ForeignKey(nameof(Shared_Finding_ID))]
        public SharedFinding SharedFinding { get; set; } = null!;

        [ForeignKey(nameof(Review_Notice_ID))]
        public ReviewNotice ReviewNotice { get; set; } = null!;
    }
}
