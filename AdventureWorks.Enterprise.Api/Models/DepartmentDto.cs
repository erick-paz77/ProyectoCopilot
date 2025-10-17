namespace AdventureWorks.Enterprise.Api.Models
{
    public class DepartmentDto
    {
        public short DepartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
    }
}