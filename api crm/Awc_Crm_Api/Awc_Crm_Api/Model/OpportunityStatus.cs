using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("TBL_OPPORTUNITY_STATUS")]
    public class OpportunityStatus
    {
        [Key]
        [Column("OS_ID")]
        public int StatusId { get; set; }

        [Column("STATUS_NAME")]
        [Required]
        [StringLength(50)]
        public string? StatusName { get; set; }

        [Column("STATUS_DESCRIPTION")]
        [StringLength(200)]
        public string? StatusDescription { get; set; }

        [Column("DISPLAY_ORDER")]
        public int? DisplayOrder { get; set; }

        [Column("COLOR_CODE")]
        [StringLength(20)]
        public string? ColorCode { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UpdatedAt { get; set; }

        [Column("CREATED_BY_ID")]
        public int? CreatedById { get; set; }

        [Column("UPDATED_BY_ID")]
        public int? UpdatedById { get; set; }

        [Column("ACTIVE")]
        public bool? Active { get; set; }
    }
}