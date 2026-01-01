namespace CAFM.Application.DTOs.Status
{
    public class CreateStatusDto
    {
        public string Name { get; set; } = string.Empty;
        public bool IsClosedState { get; set; }
    }
}
