namespace CAFM.Application.DTOs.WorkOrderComment
{
    public class CreateWorkOrderCommentDto
    {
        public Guid WorkOrderId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
    }
}
