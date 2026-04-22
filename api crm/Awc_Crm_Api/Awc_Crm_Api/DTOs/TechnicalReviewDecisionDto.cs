namespace Awc_Crm_Api.DTOs
{
    public class TechnicalReviewDecisionDto
    {
        public long LeadId { get; set; }
        public string? Decision { get; set; }
        public string? Comment { get; set; }
        public int? UpdatedBy { get; set; }
    }

    public class ReviewDecisionDto
    {
        public long LeadId { get; set; }
        public string? Decision { get; set; }
        public string? Comment { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
