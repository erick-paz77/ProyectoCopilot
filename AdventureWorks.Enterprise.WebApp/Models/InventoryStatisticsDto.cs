namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class InventoryStatisticsDto
    {
        public int TotalProducts { get; set; }
        public long TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public int ProductsNeedingReorder { get; set; }
        public int LowStockProducts { get; set; }
        public double AverageQuantity { get; set; }
        
        // Nuevas estadísticas de ubicación
        public int TotalLocations { get; set; }
        public double AverageCostRate { get; set; }
        public decimal TotalAvailability { get; set; }
    }
}