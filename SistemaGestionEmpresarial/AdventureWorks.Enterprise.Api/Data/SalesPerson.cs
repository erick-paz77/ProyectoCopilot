using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class SalesPerson
    {
        [Key]
        public int BusinessEntityId { get; set; }
        public int? TerritoryId { get; set; }
        public decimal? SalesQuota { get; set; }
        [Required]
        public decimal Bonus { get; set; }
        [Required]
        public decimal CommissionPct { get; set; }
        [Required]
        public decimal SalesYtd { get; set; }
        [Required]
        public decimal SalesLastYear { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}