using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    [Table("Department", Schema = "HumanResources")]
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public short DepartmentId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string GroupName { get; set; } = string.Empty;
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}