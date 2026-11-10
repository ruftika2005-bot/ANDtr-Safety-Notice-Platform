using ANDtr_Safety_Notice_Platform.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class Manufacturer
    {
        [Key]
        public int Manufacturer_ID { get; set; }

        [Required]
        public string Manufacturer_Name { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public List<Notice> Notices { get; set; } = new();
    }
}