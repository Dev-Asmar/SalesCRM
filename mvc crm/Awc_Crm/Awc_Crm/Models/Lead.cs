namespace Awc_Crm.Models
{
    public class Lead
    {
        public int LeadId { get; set; }
        public string CompanyName { get; set; }
        public string ContactPersonName { get; set; }
        public string LeadSourceEmail { get; set; }
        public string LeadSourceMobileNo { get; set; }
        public string ProjectName { get; set; }
        public decimal TotalOpportunitySizeInr { get; set; }
        public int ProductTypeId { get; set; }
        public int SubProductId { get; set; }
        public int OpportunityStatusId { get; set; }
        public int LeadSourceId { get; set; }
        public int IndustryId { get; set; }
        public int TechPersonAwcId { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
