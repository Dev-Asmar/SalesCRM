namespace Awc_Crm_Api.DTOs
{
    public class OpportunityStatusDto
    {
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string? StatusDescription { get; set; }
        public int? DisplayOrder { get; set; }
        public string? ColorCode { get; set; }
    }
}