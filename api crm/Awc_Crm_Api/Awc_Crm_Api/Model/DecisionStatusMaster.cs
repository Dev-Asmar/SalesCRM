namespace Awc_Crm_Api.Model
{
    
    public class DecisionStatusMaster
    {
        public int DStatusId { get; set; }
        public string DStatusName { get; set; }

        // Navigation Property
        public ICollection<QualifyLeadBant> QualifyLeadBants { get; set; }
    }
}
