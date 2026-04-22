using Newtonsoft.Json;

namespace Awc_Crm.Models
{
    public class ServiceTypeDto
    {
        public int Id { get; set; }
        [JsonProperty("typeName")]
        public string TypeName { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool Active { get; set; }
    }
}
