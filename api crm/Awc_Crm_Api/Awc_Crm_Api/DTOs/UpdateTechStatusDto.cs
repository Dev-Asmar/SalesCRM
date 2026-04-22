namespace Awc_Crm_Api.DTOs
{
    public class UpdateTechStatusDto
    {
        public long Id { get; set; }
        public int TechStatus { get; set; } // 1, 2
        public string? Comments { get; set; }
        public int UpdatedBy { get; set; }
    }
}
