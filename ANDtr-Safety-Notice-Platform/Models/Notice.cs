using ANDtr_Safety_Notice_Platform.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class Notice
    {
        [Key]
        public int Notice_ID { get; set; }

        // Compatibility alias for Member 1 (NoticeId)
        [NotMapped]
        public int NoticeId
        {
            get => Notice_ID;
            set => Notice_ID = value;
        }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Manufacturer { get; set; } = string.Empty;

        public string EquipmentType { get; set; } = string.Empty;

        public int? Manufacturer_ID { get; set; }
        public Manufacturer? ManufacturerDetails { get; set; }

        public int? EquipmentType_ID { get; set; }
        public EquipmentType? EquipmentTypeDetails { get; set; }


        public string Summary { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string HazardRisk { get; set; } = string.Empty;

        public string RecommendedAction { get; set; } = string.Empty;

        public string Severity { get; set; } = "Medium";

        public string Notice_Reference { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public string Serial_Numbers { get; set; } = string.Empty;
        
        public string SourceUrl { get; set; } = string.Empty;

        public DateTime DatePublished { get; set; } = DateTime.Now;

        // Additional FDA dataset properties

        public string ProductCode { get; set; } = string.Empty;

        public string ProductCodeName { get; set; } = string.Empty;

        public string RegulationNumber { get; set; } = string.Empty;

        public string RecallClass { get; set; } = string.Empty;

        public DateTime? ClassificationDate { get; set; }

        public DateTime? TerminationDate { get; set; }

        public string FEINumber { get; set; } = string.Empty;

        // Compatibility alias for Member 1 (NoticeDate)
        [NotMapped]
        public DateTime NoticeDate
        {
            get => DatePublished;
            set => DatePublished = value;
        }

        
    }
    
    }