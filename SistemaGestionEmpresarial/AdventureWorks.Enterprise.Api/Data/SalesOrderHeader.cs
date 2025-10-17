using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class SalesOrderHeader
    {
        [Key]
        public int SalesOrderId { get; set; }
        [Required]
        public byte RevisionNumber { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        [Required]
        public byte Status { get; set; }
        [Required]
        public bool OnlineOrderFlag { get; set; }
        public string? SalesOrderNumber { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public string? AccountNumber { get; set; }
        [Required]
        public int CustomerId { get; set; }
        public int? SalesPersonId { get; set; }
        public int? TerritoryId { get; set; }
        [Required]
        public int BillToAddressId { get; set; }
        [Required]
        public int ShipToAddressId { get; set; }
        [Required]
        public int ShipMethodId { get; set; }
        public int? CreditCardId { get; set; }
        public string? CreditCardApprovalCode { get; set; }
        public int? CurrencyRateId { get; set; }
        [Required]
        public decimal SubTotal { get; set; }
        [Required]
        public decimal TaxAmt { get; set; }
        [Required]
        public decimal Freight { get; set; }
        public decimal? TotalDue { get; set; }
        public string? Comment { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}