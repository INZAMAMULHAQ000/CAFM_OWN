namespace CAFM.Application.DTOs.WorkOrderComment
{
    public class WorkOrderCommentResponseDto
    {
        public Guid Id { get; set; }
        public Guid WorkOrderId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
