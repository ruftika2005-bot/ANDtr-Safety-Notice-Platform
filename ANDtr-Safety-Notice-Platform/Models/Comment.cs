using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class Comment
    {
        [Key]
        public int Comment_ID { get; set; }

        // Foreign keys
        public int Shared_Finding_ID { get; set; }

        public int User_ID { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public DateTime? Read_At { get; set; }

        public string? Employee_Reply { get; set; }

        public int? Replied_By { get; set; }

        // Navigation properties
        [ForeignKey(nameof(Shared_Finding_ID))]
        public SharedFinding SharedFinding { get; set; } = null!;

        [ForeignKey(nameof(User_ID))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(Replied_By))]
        public User? RepliedByUser { get; set; }
    }
}