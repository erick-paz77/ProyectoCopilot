using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class EmployeeDepartmentHistory
    {
        [Key]
        public int BusinessEntityId { get; set; }
        [Key]
        public DateTime StartDate { get; set; }
        [Key]
        public short DepartmentId { get; set; }
        [Key]
        public byte ShiftId { get; set; }
        [Required]
        public DateTime? EndDate { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}