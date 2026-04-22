using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class UpdateOpportunityStatusDto
    {
        [StringLength(50)]
        public string? StatusName { get; set; }

        [StringLength(200)]
        public string? StatusDescription { get; set; }

        [Range(0, 999)]
        public int? DisplayOrder { get; set; }

        [StringLength(20)]
        [RegularExpression("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Invalid color code format. Use HEX format (e.g., #FF0000)")]
        public string? ColorCode { get; set; }

        public int? UpdatedById { get; set; }

        public bool? Active { get; set; }
    }
}