using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    [Table("Person", Schema = "Person")]
    public class Person
    {
        [Key]
        public int BusinessEntityId { get; set; }
        [Required]
        [MaxLength(2)]
        public string PersonType { get; set; } = string.Empty;
        [Required]
        public bool NameStyle { get; set; }
        public string? Title { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        [Required]
        public string LastName { get; set; } = string.Empty;
        public string? Suffix { get; set; }
        [Required]
        public int EmailPromotion { get; set; }
        public string? AdditionalContactInfo { get; set; }
        public string? Demographics { get; set; }
        [Required]
        public Guid RowGuid { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}