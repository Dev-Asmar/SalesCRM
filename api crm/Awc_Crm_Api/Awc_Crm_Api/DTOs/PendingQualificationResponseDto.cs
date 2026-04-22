namespace Awc_Crm_Api.DTOs
{
    public class PendingQualificationResponseDto
    {
        public long LeadId { get; set; }
        public string? CompanyName { get; set; }
        public string? ProjectName { get; set; }
        public decimal? AvgBantScore { get; set; }
        public string? SalesStatus { get; set; }
        public string? TechStatus { get; set; }
        public string? Comments { get; set; }
        public string? CreatedByUserName { get; set; }
    }
}
