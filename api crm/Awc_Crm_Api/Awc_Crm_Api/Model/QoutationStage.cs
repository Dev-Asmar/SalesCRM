using Awc_Crm_Api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Model
{
   
        [Table("TBL_QOUTATION_STAGE")]
        public class QoutationStage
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

            [Column("COMMENTS")]
            [StringLength(500)]
            public string? Comments { get; set; }

            [Column("STATUS_ID")]
            public int StatusId { get; set; } = 1;

            [Column("CREATED_AT")]
            public DateTime? CreatedAt { get; set; }

            [Column("CREATED_BY")]
            public int? CreatedBy { get; set; }

            [Column("UPDATED_AT")]
            public DateTime? UpdatedAt { get; set; }

            [Column("UPDATED_BY")]
            public int? UpdatedBy { get; set; }

            [Column("IS_ACTIVE")]
            public bool IsActive { get; set; } = true;


            [ForeignKey("LeadId")]
            public LeadDetail? Lead { get; set; }

            [ForeignKey("StatusId")]
            public DecisionStatusMaster? Status { get; set; }
        }
    }

