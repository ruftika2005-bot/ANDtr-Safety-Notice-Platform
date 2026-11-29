using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class ReviewNotice
    {
        [Key]
        public int Review_Notice_ID { get; set; }

        // Foreign keys
        public int Review_ID { get; set; }

        public int Notice_ID { get; set; }

        public string Employee_Note { get; set; } = string.Empty;

        public DateTime Added_At { get; set; } = DateTime.UtcNow;

        public string Priority { get; set; } = "Medium";

        // Nullable foreign key
        public int? Group_ID { get; set; }

        public int Display_Order { get; set; }

        public bool Is_Shared { get; set; } = false;

        public string Analysis_Finding { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey(nameof(Review_ID))]
        public Review Review { get; set; } = null!;

        [ForeignKey(nameof(Notice_ID))]
        public Notice Notice { get; set; } = null!;

        [ForeignKey(nameof(Group_ID))]
        public ReviewGroup? ReviewGroup { get; set; }
    }
}