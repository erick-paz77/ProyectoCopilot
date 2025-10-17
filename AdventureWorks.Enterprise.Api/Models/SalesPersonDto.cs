namespace AdventureWorks.Enterprise.Api.Models
{
    public class SalesPersonDto
    {
        public int BusinessEntityId { get; set; }
        public int? TerritoryId { get; set; }
        public decimal? SalesQuota { get; set; }
        public decimal SalesYtd { get; set; }
        public decimal SalesLastYear { get; set; }
    }
}