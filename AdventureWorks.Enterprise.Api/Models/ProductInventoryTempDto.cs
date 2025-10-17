namespace AdventureWorks.Enterprise.Api.Models
{
    public class ProductInventoryTempDto
    {
        public int ProductId { get; set; }
        public short LocationId { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public string ProductColor { get; set; } = string.Empty;
        public string ProductSize { get; set; } = string.Empty;
        public decimal? ListPrice { get; set; }
        public decimal? StandardCost { get; set; }
        public short? SafetyStockLevel { get; set; }
        public short? ReorderPoint { get; set; }
        public int? DaysToManufacture { get; set; }
        public string SubcategoryName { get; set; } = string.Empty;
        
        // Nuevos campos de ubicación
        public string LocationName { get; set; } = string.Empty;
        public decimal LocationCostRate { get; set; }
        public decimal LocationAvailability { get; set; }
    }
}