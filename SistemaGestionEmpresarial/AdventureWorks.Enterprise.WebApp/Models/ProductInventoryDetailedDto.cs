namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class ProductInventoryDetailedDto
    {
        public int ProductId { get; set; }
        public short LocationId { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
        
        // Información del producto
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public string ProductColor { get; set; } = string.Empty;
        public string ProductSize { get; set; } = string.Empty;
        public decimal ListPrice { get; set; }
        public decimal StandardCost { get; set; }
        public short SafetyStockLevel { get; set; }
        public short ReorderPoint { get; set; }
        public int DaysToManufacture { get; set; }
        public string SubcategoryName { get; set; } = string.Empty;
        
        // Información de ubicación (NUEVO)
        public string LocationName { get; set; } = string.Empty;
        public decimal LocationCostRate { get; set; }
        public decimal LocationAvailability { get; set; }
        
        // Campos calculados originales
        public string StockStatus { get; set; } = string.Empty;
        public decimal TotalValue { get; set; }
        public bool NeedsReorder { get; set; }
        
        // Nuevos campos calculados de ubicación
        public decimal LocationCostPerUnit { get; set; }
        public decimal TotalLocationCost { get; set; }
    }
}