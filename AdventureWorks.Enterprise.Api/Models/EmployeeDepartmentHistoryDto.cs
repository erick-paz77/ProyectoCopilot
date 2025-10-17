namespace AdventureWorks.Enterprise.Api.Models
{
    public class EmployeeDepartmentHistoryDto
    {
        public int BusinessEntityId { get; set; }
        public short DepartmentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}