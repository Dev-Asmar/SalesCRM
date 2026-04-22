using System;

namespace Awc_Crm_Api.DTOs
{
    public class ServiceCategoryDto
    {
        public int Id { get; set; }
        public string? ProjectTypeName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }
}