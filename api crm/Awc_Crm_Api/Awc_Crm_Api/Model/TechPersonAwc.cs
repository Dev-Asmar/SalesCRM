using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Model
{
    [Table("TBL_TECHPERSONAWC")]
    public class TechPersonAwc
    {
        [Key]
        [Column("TECHP_ID")]
        public int TechpId { get; set; }

        [Column("TECHPERSONAWCID")]
        public string? TechpersonAwcId { get; set; }

        [Column("TECHPERSONNAME")]
        public string? TechpersonName { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("ACTIVE")]
        public bool? Active { get; set; }
    }
}
