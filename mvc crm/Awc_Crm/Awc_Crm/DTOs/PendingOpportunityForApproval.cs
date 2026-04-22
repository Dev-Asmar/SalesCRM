namespace Awc_Crm.DTOs
{
    public class PendingOpportunityForApprovalDto
    {
  
        public int LeadId { get; set; }
        public string ?CompanyName { get; set; }
        public string? ProjectName { get; set; }
        public string ?Comments { get; set; }
        public int? StatusId { get; set; }
        public string ?StatusName { get; set; }
        public DateTime ?CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
    }
}
