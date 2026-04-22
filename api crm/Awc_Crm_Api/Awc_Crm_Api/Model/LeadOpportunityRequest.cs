using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.Models
{
    public class LeadOpportunityRequest
    {
        // Company Details
        [Required]
        [StringLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string ContactPersonName { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? LeadSourceEmail { get; set; }

        [StringLength(20)]
        public string? LeadSourceMobileNo { get; set; }

        [StringLength(200)]
        public string? ProjectName { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? TotalOpportunitySizeInr { get; set; }

        public int? ProductTypeId { get; set; }
        public int? SubProductId { get; set; }
        public int? OpportunityStatusId { get; set; }
        public int? LeadSourceId { get; set; }
        public int? IndustryId { get; set; }
        public int? TechPersonAwcId { get; set; }
        public string? Remarks { get; set; }
        public int? CreatedById { get; set; }
        public bool? NotifySalesTeam { get; set; }
    }

    // For the simple endpoint
    public class SimpleLeadRequest
    {
        [Required]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        public string ContactPersonName { get; set; } = string.Empty;

        [EmailAddress]
        public string? EmailAddress { get; set; }

        public string? PhoneNumber { get; set; }

        public string? ProjectName { get; set; }

        public int? IndustryId { get; set; }
        public int? MainProductId { get; set; }
        public int? LeadSourceId { get; set; }
        public int? OpportunityStatusId { get; set; }
        public decimal? OpportunitySize { get; set; }
        public int? Quantity { get; set; }
        public string? Remarks { get; set; }
    }
}