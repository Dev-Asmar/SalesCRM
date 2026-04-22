using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class UpdateIndustryDto
    {
        [StringLength(100)]
        public string? IndustryType { get; set; }

        public bool? Active { get; set; }
    }
}