namespace AdventureWorks.Enterprise.Api.Models
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public int? PersonId { get; set; }
        public int? StoreId { get; set; }
        public int? TerritoryId { get; set; }
        public string? AccountNumber { get; set; }
    }
}