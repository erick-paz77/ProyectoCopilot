namespace AdventureWorks.Enterprise.Api.Models
{
    public class ProductSubcategoryDto
    {
        public int ProductSubcategoryId { get; set; }
        public int ProductCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}