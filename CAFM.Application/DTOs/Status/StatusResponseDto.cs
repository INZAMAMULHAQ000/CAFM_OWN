namespace CAFM.Application.DTOs.Status
{
    public class StatusResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsClosedState { get; set; }
    }
}
