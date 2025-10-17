namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class LocationAnalysisDto
    {
        public short LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public decimal CostRate { get; set; }
        public decimal Availability { get; set; }
        public int ProductCount { get; set; }
        public long TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public double AverageQuantity { get; set; }
    }
}