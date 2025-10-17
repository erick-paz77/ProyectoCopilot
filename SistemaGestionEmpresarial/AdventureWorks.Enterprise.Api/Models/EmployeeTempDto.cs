namespace AdventureWorks.Enterprise.Api.Models
{
    public class EmployeeTempDto
    {
        public int BusinessEntityId { get; set; }
        public string NationalIdNumber { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool CurrentFlag { get; set; }
        public string FullName { get; set; } = string.Empty;
        public short? DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}