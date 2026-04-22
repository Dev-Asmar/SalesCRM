using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class UpdateLeadDto
    {
        [Required]
        public long LeadId { get; set; }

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

        public int? ProjectTypeId { get; set; }
        public int? ProductTypeId { get; set; }
        public int? SubProductId { get; set; }
        public int? OpportunityStatusId { get; set; }
        public int? LeadSourceId { get; set; }
        public int? IndustryId { get; set; }
        public int? TechPersonAwcId { get; set; }
        public string? Remarks { get; set; }

        public DateTime? ExpectedClosureDate { get; set; }

        // Optional: Add these fields if you want to update them
        public int? CurrentStageId { get; set; }
        public DateTime? TechQualifiedAt { get; set; }
        public DateTime? QuotationSentAt { get; set; }
        public DateTime? SalesOrderReceivedAt { get; set; }
        public DateTime? InvoicedAt { get; set; }
        public decimal? QuotationAmount { get; set; }
        public decimal? FinalOrderAmount { get; set; }
        public bool? IsActive { get; set; }

        [Required]
        public int UpdatedById { get; set; }
        public string SOWBRDDocUrl { get; set; }
        public bool? BANTRequired { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? Quantity { get; set; }
        public int? Duration { get; set; }
    }
}