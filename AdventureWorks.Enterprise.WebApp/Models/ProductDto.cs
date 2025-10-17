namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public decimal ListPrice { get; set; }
        public decimal StandardCost { get; set; }
        public int DaysToManufacture { get; set; }
        public int? ProductSubcategoryId { get; set; }
        public DateTime SellStartDate { get; set; }
    }
}