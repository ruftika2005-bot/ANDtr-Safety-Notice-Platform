using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class ReviewGroup
    {
        [Key]
        public int Group_ID { get; set; }

        // Foreign key
        public int Review_ID { get; set; }

        [Required]
        public string Group_Name { get; set; } = string.Empty;

        public int Display_Order { get; set; }

        // Navigation property
        [ForeignKey(nameof(Review_ID))]
        public Review Review { get; set; } = null!;
    }
}
