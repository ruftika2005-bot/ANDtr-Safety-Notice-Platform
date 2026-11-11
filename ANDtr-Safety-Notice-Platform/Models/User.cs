using System;
using System.ComponentModel.DataAnnotations;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class User
    {
        [Key]
        public int User_ID { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password_Hash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Customer";

        public string Company_Name { get; set; } = string.Empty;

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}