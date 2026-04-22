namespace Awc_Crm.DTOs
{

    public class LeadViewDto
    {
        public long LeadId { get; set; }
        public string? CompanyName { get; set; }
        public string? ContactPersonName { get; set; }
        public string? LeadSourceEmail { get; set; }
        public string? LeadSourceMobileNo { get; set; }
        public string? ProjectName { get; set; }
        public decimal? TotalOpportunitySizeInr { get; set; }
        //Type NEW Renew
        public int? TypeId { get; set; }
        public string? TypeName { get; set; }
        //ProjectType
        public string? ProjectTypeName { get; set; }

        public int? ProjectTypeId { get; set; }

        // Product
        public int? ProductTypeId { get; set; }
        public string? ProductTypeName { get; set; }

        public int? SubProductId { get; set; }
        public string? SubProductName { get; set; }



        // Opportunity
        public int? OpportunityStatusId { get; set; }
        public string? OpportunityStatusName { get; set; }

        // Lead Source
        public int? LeadSourceId { get; set; }
        public string? LeadSourceName { get; set; }

        // Industry
        public int? IndustryId { get; set; }
        public string? IndustryName { get; set; }

        // Tech Person
        public int? TechPersonAwcId { get; set; }
        public string? TechPersonName { get; set; }

        // Created / Updated
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }

        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }

        // Dates
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Status
        public bool IsActive { get; set; }
        public int? CurrentStageId { get; set; }

        // BANT Scores
        public int? BudgetScore { get; set; }
        public int? AuthorityScore { get; set; }
        public int? NeedScore { get; set; }
        public int? TimelineScore { get; set; }
        public int? BantScore { get; set; }
        public bool? BANTRequired { get; set; }
        public string? BantDocUrl { get; set; }

        // Pipeline Dates
        public DateTime? TechQualifiedAt { get; set; }
        public DateTime? QuotationSentAt { get; set; }
        public DateTime? SalesOrderReceivedAt { get; set; }
        public DateTime? InvoicedAt { get; set; }

        // Amounts
        public decimal? QuotationAmount { get; set; }
        public decimal? FinalOrderAmount { get; set; }

        // Misc
        public string? Remarks { get; set; }
        public DateTime? ExpectedClosureDate { get; set; }
        public string? SowbrdDocUrl { get; set; }

        public decimal? UnitPrice { get; set; }
        public int?    Quantity { get; set; }
        public int? Duration { get; set; }
    }
}
