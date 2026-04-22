using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("PRODUCTMASTER")]
    public class ProductMaster
    {
        [Key]
        [Column("PRODUCTID")]
        public int ProductId { get; set; }

        [Column("PRODUCTNAME")]
        [StringLength(200)]
        public string? ProductName { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("ACTIVE")]
        public bool? Active { get; set; }
    }
}