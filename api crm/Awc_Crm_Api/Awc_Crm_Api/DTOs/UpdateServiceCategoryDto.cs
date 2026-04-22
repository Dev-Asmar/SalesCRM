using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class UpdateServiceCategoryDto
    {
        [StringLength(50)]
        public string? ServiceCategoryName { get; set; }

        public bool? Active { get; set; }
    }
}