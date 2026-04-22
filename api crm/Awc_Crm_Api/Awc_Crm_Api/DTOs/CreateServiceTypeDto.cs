using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class CreateServiceTypeDto
    {
        [Required]
        [StringLength(50)]
        public string ServiceName { get; set; } = string.Empty;

        public bool? Active { get; set; } = true;
    }
}