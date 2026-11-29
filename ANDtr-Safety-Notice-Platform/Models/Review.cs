using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class Review
    {
        [Key]
        public int Review_ID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Saved";

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public DateTime Updated_At { get; set; } = DateTime.UtcNow;

        // Foreign key
        public int Employee_ID { get; set; }

        // Navigation property
        [ForeignKey(nameof(Employee_ID))]
        public User Employee { get; set; } = null!;
    }
}