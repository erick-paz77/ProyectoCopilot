namespace AdventureWorks.Enterprise.WebApp.Models
{
    public class ProductInventoryDto
    {
        public int ProductId { get; set; }
        public short LocationId { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
    }
}