using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("TBL_INDUSTRY")]
    public class Industry
    {
        [Key]
        [Column("I_ID")]
        public int IndustryId { get; set; }

        [Column("INDUSTRYTYPE")]
        [StringLength(100)]
        public string? IndustryType { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("ACTIVE")]
        public bool? Active { get; set; }
    }
}