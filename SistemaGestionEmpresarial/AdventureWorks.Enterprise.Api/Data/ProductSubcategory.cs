using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class ProductSubcategory
    {
        [Key]
        public int ProductSubcategoryId { get; set; }
        [Required]
        public int ProductCategoryId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}