namespace Awc_Crm_Api.DTOs
{
    public class LeadByUserDto
    {
        public long LeadId { get; set; }
        public string CompanyName { get; set; }
        public string ProjectName { get; set; }
        public decimal TotalOpportunitySizeInr { get; set; }
        public string ProductName { get; set; }
        public string StatusName { get; set; }
    }
}
