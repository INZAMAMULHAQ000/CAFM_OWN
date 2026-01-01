namespace CAFM.Application.DTOs.WorkOrderTask
{
    public class WorkOrderTaskResponseDto
    {
        public Guid Id { get; set; }
        public Guid WorkOrderId { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
