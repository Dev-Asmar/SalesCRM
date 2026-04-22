using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class CreateProductMasterDto
    {
        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;

        public bool? Active { get; set; } = true;
    }
}