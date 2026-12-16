using ANDtr_Safety_Notice_Platform.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class EquipmentType
    {
        [Key]
        public int EquipmentType_ID { get; set; }

        [Required]
        public string Type_Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<Notice> Notices { get; set; } = new();
    }
}
