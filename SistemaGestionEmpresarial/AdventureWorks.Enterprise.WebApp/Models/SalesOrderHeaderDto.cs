namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class SalesOrderHeaderDto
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
        
        // Nueva información del cliente
        public string? CustomerName { get; set; }
        public string? CustomerAccountNumber { get; set; }
        
        // Nueva información del vendedor
        public int? SalesPersonId { get; set; }
        public string? SalesPersonName { get; set; }
    }
}