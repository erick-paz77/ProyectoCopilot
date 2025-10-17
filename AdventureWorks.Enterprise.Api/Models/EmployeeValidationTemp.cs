namespace AdventureWorks.Enterprise.Api.Models
{
    public class EmployeeValidationTemp
    {
        public int BusinessEntityId { get; set; }
        public string NationalIdNumber { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool CurrentFlag { get; set; }
    }
}