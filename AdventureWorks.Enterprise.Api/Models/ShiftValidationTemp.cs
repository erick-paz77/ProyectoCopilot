namespace AdventureWorks.Enterprise.Api.Models
{
    public class ShiftValidationTemp
    {
        public byte ShiftId { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}