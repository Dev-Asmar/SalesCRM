using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class CreateIndustryDto
    {
        [Required]
        [StringLength(100)]
        public string IndustryType { get; set; } = string.Empty;

        public bool? Active { get; set; } = true;
    }
}