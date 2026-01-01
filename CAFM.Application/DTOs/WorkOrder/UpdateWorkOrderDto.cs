namespace CAFM.Application.DTOs.WorkOrder
{
    public class UpdateWorkOrderDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        // Add other updateable fields as needed
    }
}
