namespace CAFM.Application.DTOs.WorkOrderTask
{
    public class CreateWorkOrderTaskDto
    {
        public Guid WorkOrderId { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
    }
}
