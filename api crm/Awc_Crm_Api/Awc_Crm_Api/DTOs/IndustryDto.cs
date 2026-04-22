using System;

namespace Awc_Crm_Api.DTOs
{
    public class IndustryDto
    {
        public int IndustryId { get; set; }
        public string? IndustryType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }
}