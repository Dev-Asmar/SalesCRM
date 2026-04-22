using System;

namespace Awc_Crm_Api.DTOs
{
    public class LeadDetailDto
    {
        public long LeadId { get; set; }
        public string? CompanyName { get; set; }
        public string? ContactPersonName { get; set; }
        public string? LeadSourceEmail { get; set; }
        public string? LeadSourceMobileNo { get; set; }
        public string? ProjectName { get; set; }
        public decimal? TotalOpportunitySizeInr { get; set; }
        public int? ProductTypeId { get; set; }
        public int? SubProductId { get; set; }
        public int? OpportunityStatusId { get; set; }
        public int? LeadSourceId { get; set; }
        public int? IndustryId { get; set; }
        public int? TechPersonAwcId { get; set; }
        public string? Remarks { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsActive { get; set; }
        public int? CurrentStageId { get; set; }
        public DateTime? TechQualifiedAt { get; set; }
        public DateTime? QuotationSentAt { get; set; }
        public DateTime? SalesOrderReceivedAt { get; set; }
        public DateTime? InvoicedAt { get; set; }
        public decimal? QuotationAmount { get; set; }
        public decimal? FinalOrderAmount { get; set; }
        public DateTime? ExpectedClosureDate { get; set; }
        public int? TypeId { get; set; }  // Newly added field
        public string? SOWBRDDocUrl { get; set; } // New field for SOW/BRD document URL
        public bool? BANTRequired { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
    }
}