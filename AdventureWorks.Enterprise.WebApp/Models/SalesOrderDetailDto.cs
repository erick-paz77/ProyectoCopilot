namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class SalesOrderDetailDto
    {
        public int SalesOrderId { get; set; }
        public int SalesOrderDetailId { get; set; }
        public short OrderQty { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? LineTotal { get; set; }
        
        // Nueva información del producto
        public string? ProductName { get; set; }
        public string? ProductNumber { get; set; }
        public string? ProductColor { get; set; }
        public string? ProductSize { get; set; }
    }
}