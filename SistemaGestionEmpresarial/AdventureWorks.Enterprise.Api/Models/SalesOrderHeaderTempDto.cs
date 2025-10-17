namespace AdventureWorks.Enterprise.Api.Models
{
    public class SalesOrderHeaderTempDto
    {
        public int SalesOrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public int CustomerId { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmt { get; set; }
        public decimal Freight { get; set; }
        public decimal? TotalDue { get; set; }
        public byte Status { get; set; }
        public int? SalesPersonId { get; set; }
        
        // Información del cliente
        public string? CustomerName { get; set; }
        public string? CustomerAccountNumber { get; set; }
        
        // Información del vendedor
        public string? SalesPersonName { get; set; }
    }
}