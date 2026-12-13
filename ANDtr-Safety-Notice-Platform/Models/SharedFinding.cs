using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class SharedFinding
    {
        [Key]
        public int Shared_Finding_ID { get; set; }

        // Foreign keys
        public int Review_ID { get; set; }

        public int Customer_ID { get; set; }

        public int Shared_By_User_ID { get; set; }

        public DateTime Shared_At { get; set; } = DateTime.UtcNow;

        [Required]
        public string Finding_Title { get; set; } = string.Empty;

        public string Analysis_Finding { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey(nameof(Review_ID))]
        public Review Review { get; set; } = null!;

        [ForeignKey(nameof(Customer_ID))]
        public User Customer { get; set; } = null!;

        [ForeignKey(nameof(Shared_By_User_ID))]
        public User SharedByUser { get; set; } = null!;
    }
}