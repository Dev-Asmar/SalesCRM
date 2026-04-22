namespace Awc_Crm_Api.DTOs
{
    public class SaveLeadBantRequest
    {
        public long LeadId { get; set; }

        public string? CompanyName { get; set; }
        public string? ProjectName { get; set; }
        public string? BantDocUrl { get; set; }

        public int? BudgetScore { get; set; }
        public int? AuthorityScore { get; set; }
        public int? NeedScore { get; set; }
        public int? TimelineScore { get; set; }

        public int? BantScore { get; set; }

        public string? Comments { get; set; }

        public string SalesStatus { get; set; } = null!; // Required

        public int UserId { get; set; }
    }
}
