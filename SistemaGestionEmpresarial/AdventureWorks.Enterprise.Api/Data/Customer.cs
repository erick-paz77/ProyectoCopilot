using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public int? PersonId { get; set; }
        public int? StoreId { get; set; }
        public int? TerritoryId { get; set; }
        public string? AccountNumber { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}