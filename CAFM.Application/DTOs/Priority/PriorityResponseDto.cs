namespace CAFM.Application.DTOs.Priority
{
    public class PriorityResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ResponseTimeMinutes { get; set; }
        public int ResolutionTimeMinutes { get; set; }
    }
}
