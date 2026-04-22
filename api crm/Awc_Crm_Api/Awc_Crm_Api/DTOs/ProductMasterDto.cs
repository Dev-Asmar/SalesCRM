using System;

namespace Awc_Crm_Api.DTOs
{
    public class ProductMasterDto
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }
}