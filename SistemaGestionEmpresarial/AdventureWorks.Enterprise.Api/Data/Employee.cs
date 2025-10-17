using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    [Table("Employee", Schema = "HumanResources")]
    public class Employee
    {
        [Key]
        public int BusinessEntityId { get; set; }
        [Required]
        [MaxLength(15)]
        public string NationalIdNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(256)]
        public string LoginId { get; set; } = string.Empty;
        
        // OrganizationNode y OrganizationLevel son campos computados - no se insertan
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string? OrganizationNode { get; set; }
        
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int? OrganizationLevel { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string JobTitle { get; set; } = string.Empty;
        [Required]
        public DateTime BirthDate { get; set; }
        [Required]
        [MaxLength(1)]
        public string MaritalStatus { get; set; } = string.Empty;
        [Required]
        [MaxLength(1)]
        public string Gender { get; set; } = string.Empty;
        [Required]
        public DateTime HireDate { get; set; }
        [Required]
        public bool SalariedFlag { get; set; }
        [Required]
        public short VacationHours { get; set; }
        [Required]
        public short SickLeaveHours { get; set; }
        [Required]
        public bool CurrentFlag { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}