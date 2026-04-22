using System;

namespace Awc_Crm_Api.DTOs
{
    public class ServiceTypeDto
    {
        public int Id { get; set; }
        public string? ServiceName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }
}