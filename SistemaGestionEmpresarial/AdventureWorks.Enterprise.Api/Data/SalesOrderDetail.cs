using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class SalesOrderDetail
    {
        [Key]
        public int SalesOrderId { get; set; }
        [Key]
        public int SalesOrderDetailId { get; set; }
        public string? CarrierTrackingNumber { get; set; }
        [Required]
        public short OrderQty { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int SpecialOfferId { get; set; }
        [Required]
        public decimal UnitPrice { get; set; }
        [Required]
        public decimal UnitPriceDiscount { get; set; }
        public decimal? LineTotal { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}