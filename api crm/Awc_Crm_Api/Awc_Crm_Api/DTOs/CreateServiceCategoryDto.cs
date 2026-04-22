using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class CreateServiceCategoryDto
    {
        [Required]
        [StringLength(50)]
        public string ServiceCategoryName { get; set; } = string.Empty;

        public bool? Active { get; set; } = true;
    }
}