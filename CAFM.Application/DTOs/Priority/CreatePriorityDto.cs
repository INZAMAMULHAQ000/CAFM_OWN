namespace CAFM.Application.DTOs.Priority
{
    public class CreatePriorityDto
    {
        public string Name { get; set; } = string.Empty;
        public int ResponseTimeMinutes { get; set; }
        public int ResolutionTimeMinutes { get; set; }
    }
}
