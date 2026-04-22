using System.ComponentModel.DataAnnotations;

namespace Awc_Crm_Api.DTOs
{
    public class CreateLeadDto
    {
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
        public int TypeId { get; set; }
        public int? ProjectTypeId { get; set; }
        public int? ProductTypeId { get; set; }
        public int? SubProductId { get; set; }
        public int? OpportunityStatusId { get; set; }
        public int? LeadSourceId { get; set; }
        public int? IndustryId { get; set; }
        public int? TechPersonAwcId { get; set; }
        public string? Remarks { get; set; }
        public DateTime? ExpectedClosureDate { get; set; }


        [Required]
        public int? CreatedById { get; set; }
        public string? SOWBRDDocUrl { get; set; }
        public bool? BANTRequired { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? Quantity { get; set; }
        public int? Duration { get; set; }
        public int? CurrentStageId { get; set; }
    }



}