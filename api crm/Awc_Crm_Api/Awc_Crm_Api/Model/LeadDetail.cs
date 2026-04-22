using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("TBL_LEADDETAILS")]
    public class LeadDetail
    {
        [Key]
        [Column("LEAD_ID")]
        public long LeadId { get; set; }

        [Column("COMPANY_NAME")]
        [StringLength(255)]
        public string? CompanyName { get; set; }

        [Column("CONTACT_PERSON_NAME")]
        [StringLength(255)]
        public string? ContactPersonName { get; set; }

        [Column("LEAD_SOURCE_EMAIL")]
        [StringLength(100)]
        public string? LeadSourceEmail { get; set; }

        [Column("LEAD_SOURCE_MOBILE_NO")]
        [StringLength(20)]
        public string? LeadSourceMobileNo { get; set; }

        [Column("PROJECT_NAME")]
        [StringLength(255)]
        public string? ProjectName { get; set; }

        [Column("TOTAL_OPPORTUNITY_SIZE_INR")]
        public decimal? TotalOpportunitySizeInr { get; set; }

        [Column("PROJECT_TYPE_ID")]
        public int? ProjectTypeId { get; set; }
        [Column("Type_Id")]
        public int? TypeId { get; set; }

        [Column("PRODUCT_TYPE_ID")]
        public int? ProductTypeId { get; set; }

        [Column("SUB_PRODUCT_ID")]
        public int? SubProductId { get; set; }

        [Column("OPPORTUNITY_STATUS_ID")]
        public int? OpportunityStatusId { get; set; }

        [Column("LEAD_SOURCE_ID")]
        public int? LeadSourceId { get; set; }

        [Column("INDUSTRY_ID")]
        public int? IndustryId { get; set; }

        [Column("TECH_PERSON_AWC_ID")]
        public int? TechPersonAwcId { get; set; }

        [Column("REMARKS")]
        public string? Remarks { get; set; }

        [Column("CREATED_BY_ID")]
        public int? CreatedById { get; set; }

        [Column("UPDATED_BY_ID")]
        public int? UpdatedById { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UpdatedAt { get; set; }

        [Column("IS_ACTIVE")]
        public bool? IsActive { get; set; }

        // New columns added to the table
        [Column("CURRENT_STAGE_ID")]
        public int CurrentStageId { get; set; }

        [Column("TECH_QUALIFIED_AT")]
        public DateTime? TechQualifiedAt { get; set; }

        [Column("QUOTATION_SENT_AT")]
        public DateTime? QuotationSentAt { get; set; }

        [Column("SALES_ORDER_RECEIVED_AT")]
        public DateTime? SalesOrderReceivedAt { get; set; }

        [Column("INVOICED_AT")]
        public DateTime? InvoicedAt { get; set; }

        [Column("QUOTATION_AMOUNT")]
        public decimal? QuotationAmount { get; set; }

        [Column("FINAL_ORDER_AMOUNT")]
        public decimal? FinalOrderAmount { get; set; }

        [Column("EXPECTED_CLOSURE_DATE")]
        public DateTime? ExpectedClosureDate { get; set; }

        [Column("SOWBRDDocUrl")]
        public string? SOWBRDDocUrl { get; set; }

        [Column("BANTRequired")]
        public bool? BANTRequired { get; set; }

        [Column("UNIT_PRICE")]
        public decimal? UnitPrice { get; set; }
        [Column("Quantity")]
        public int? Quantity { get; set; }
        [Column("Duration")]
        public int? Duration { get; set; }
    }
}