using System;

namespace Awc_Crm_Api.DTOs
{
    public class SubProductDto
    {
        public int SubProductId { get; set; }
        public int? ProductId { get; set; }
        public string? SubProductName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }

        // Optional: Include product name for convenience
        public string? ProductName { get; set; }
    }
}