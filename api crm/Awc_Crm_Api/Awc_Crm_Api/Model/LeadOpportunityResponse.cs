using System;

namespace Awc_Crm_Api.Models
{
    public class LeadOpportunityResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public long? LeadId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CompanyName { get; set; }
        public string? ProjectName { get; set; }
        public decimal? TotalOpportunitySize { get; set; }
        public string? OpportunityStatus { get; set; }
    }
}