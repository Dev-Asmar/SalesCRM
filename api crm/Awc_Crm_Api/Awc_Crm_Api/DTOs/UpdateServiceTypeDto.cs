using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class UpdateServiceTypeDto
    {
       
        public string? ServiceName { get; set; }

        public bool? Active { get; set; }
    }
}