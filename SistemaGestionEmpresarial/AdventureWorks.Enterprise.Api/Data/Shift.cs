using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    [Table("Shift", Schema = "HumanResources")]
    public class Shift
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // No auto-incrementar
        public byte ShiftId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public TimeSpan StartTime { get; set; }
        [Required]
        public TimeSpan EndTime { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}