using System;

namespace CAFM.Application.DTOs.WorkOrderAttachment
{
    public class UploadWorkOrderAttachmentRequestDto
    {
        public Guid WorkOrderId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty; // e.g., "photo", "document"
        public Guid? TaskId { get; set; } // Optional - if attachment is for a specific task
    }
}