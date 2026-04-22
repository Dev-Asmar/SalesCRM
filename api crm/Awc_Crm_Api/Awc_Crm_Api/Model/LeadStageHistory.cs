using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("TBL_LEAD_STAGE_HISTORY")]
    public class LeadStageHistory
    {
        [Key]
        [Column("HISTORY_ID")]
        public long HistoryId { get; set; }

        [Column("LEAD_ID")]
        public long LeadId { get; set; }

        [Column("FROM_STAGE_ID")]
        public int? FromStageId { get; set; }

        [Column("TO_STAGE_ID")]
        public int ToStageId { get; set; }

        [Column("REMARKS")]
        [StringLength(500)]
        public string? Remarks { get; set; }

        [Column("MOVED_BY_ID")]
        public int MovedById { get; set; }

        [Column("MOVED_AT")]
        public DateTime? MovedAt { get; set; }
    }
}
