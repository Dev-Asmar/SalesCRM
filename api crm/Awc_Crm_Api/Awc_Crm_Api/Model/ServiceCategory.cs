using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("tbl_ProjectType")]
    public class ServiceCategory
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("ProjectType")]
        [StringLength(50)]
        public string? ProjectTypeName { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("ACTIVE")]
        public bool? Active { get; set; }
    }
}