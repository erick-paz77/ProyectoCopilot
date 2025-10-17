using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class ProductInventory
    {
        [Key]
        public int ProductId { get; set; }
        [Key]
        public short LocationId { get; set; }
        [Required]
        public string Shelf { get; set; } = string.Empty;
        [Required]
        public byte Bin { get; set; }
        [Required]
        public short Quantity { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}