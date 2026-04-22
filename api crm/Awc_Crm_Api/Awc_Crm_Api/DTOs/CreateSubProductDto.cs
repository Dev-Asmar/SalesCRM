using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class CreateSubProductDto
    {
        [Required]
        public int? ProductId { get; set; }

        [Required]
        [StringLength(200)]
        public string SubProductName { get; set; } = string.Empty;

        public bool? Active { get; set; } = true;
    }
}