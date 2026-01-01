namespace CAFM.Application.DTOs.WorkOrderAttachment
{
    public class CreateWorkOrderAttachmentDto
    {
        public Guid WorkOrderId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}
