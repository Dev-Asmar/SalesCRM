using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Model
{
    [Table("TBL_QUALIFY_LEAD_BANT")]
    public class QualifyLeadBant
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Column("LEAD_ID")]
        public long LeadId { get; set; }

        [Column("COMPANY_NAME")]
        [StringLength(200)]
        public string? CompanyName { get; set; }

        [Column("PROJECT_NAME")]
        [StringLength(200)]
        public string? ProjectName { get; set; }

        [Column("BUDGET_SCORE")]
        public int? BudgetScore { get; set; }

        [Column("AUTHORITY_SCORE")]
        public int? AuthorityScore { get; set; }

        [Column("NEED_SCORE")]
        public int? NeedScore { get; set; }

        [Column("TIMELINE_SCORE")]
        public int? TimelineScore { get; set; }

        [Column("BANT_SCORE")]
        public int? BantScore { get; set; }

        [Column("COMMENTS")]
        [StringLength(500)]
        public string? Comments { get; set; }

        [Column("SALES_STATUS")]
        [StringLength(20)]
        public string SalesStatus { get; set; } = string.Empty;

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UpdatedAt { get; set; }

        [Column("CREATED_BY")]
        public int? CreatedBy { get; set; }

        [Column("UPDATED_BY")]
        public int? UpdatedBy { get; set; }

        [Column("IS_ACTIVE")]
        public bool? IsActive { get; set; }

        [Column("BANTDOC_URL")]
        [StringLength(200)]
        public string? BantDocUrl { get; set; }
       
        [Column("TECH_STATUS_ID")]
        public int? TechStatusId { get; set; }

        //  Navigation Property 
        [ForeignKey("TechStatusId")]
        public DecisionStatusMaster? TechStatus { get; set; }
    }
}
