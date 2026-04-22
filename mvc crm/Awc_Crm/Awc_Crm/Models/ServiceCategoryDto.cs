using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm.Models
{
    public class ServiceCategoryDto
    {
        public int Id { get; set; }
       
        public string? ProjectTypeName { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool Active { get; set; }
    }

   
}
