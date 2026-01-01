namespace CAFM.Application.DTOs.WorkOrderTask
{
    public class UpdateWorkOrderTaskDto
    {
        public Guid Id { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
