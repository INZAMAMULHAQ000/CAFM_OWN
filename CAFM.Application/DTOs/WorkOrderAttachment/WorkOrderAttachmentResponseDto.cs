namespace CAFM.Application.DTOs.WorkOrderAttachment
{
    public class WorkOrderAttachmentResponseDto
    {
        public Guid Id { get; set; }
        public Guid WorkOrderId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}
