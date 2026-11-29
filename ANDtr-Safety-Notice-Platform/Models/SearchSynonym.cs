using System.ComponentModel.DataAnnotations;

namespace ANDtr_Safety_Notice_Platform.Models
{
    public class SearchSynonym
    {
        [Key]
        public int Synonym_ID { get; set; }

        [Required]
        public string Term { get; set; } = string.Empty;

        [Required]
        public string Similar_Term { get; set; } = string.Empty;
    }
}