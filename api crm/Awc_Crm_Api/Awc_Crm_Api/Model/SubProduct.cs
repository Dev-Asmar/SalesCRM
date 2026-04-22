using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awc_Crm_Api.Models
{
    [Table("TBL_PRODUCT")]
    public class SubProduct
    {
        [Key]
        [Column("SUBPRODUCT_ID")]
        public int SubProductId { get; set; }

        [Column("PRODUCT_ID")]
        public int? ProductId { get; set; }

        [Column("SUBPRODUCTNAME")]
        [StringLength(200)]
        public string? SubProductName { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; }

        [Column("ACTIVE")]
        public bool? Active { get; set; }
    }
}