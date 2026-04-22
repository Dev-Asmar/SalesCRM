namespace Awc_Crm.Models 
{
    public class LeadDto
    {
        public int LeadId { get; set; }
        public string ?CompanyName { get; set; }
        public string ?ContactPersonName { get; set; }
        public string ?LeadSourceEmail { get; set; }
        public string ?LeadSourceMobileNo { get; set; }
        public string ?ProjectName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public decimal TotalOpportunitySizeInr { get; set; }
        public int TypeId { get; set; }
        public int ProductTypeId { get; set; }
        public int projectTypeId { get; set; }
        public int SubProductId { get; set; }
        public int OpportunityStatusId { get; set; }
        public int LeadSourceId { get; set; }
        public int IndustryId { get; set; }
        public int TechPersonAwcId { get; set; }
        public string ?Remarks { get; set; }
        public string ?sowbrdDocUrl { get; set; }
        public bool? BANTRequired { get; set; }
        public DateTime? ExpectedClosureDate { get; set; }
        public int? CreatedById { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
        public int? CurrentStageId { get; set; }
    }
}