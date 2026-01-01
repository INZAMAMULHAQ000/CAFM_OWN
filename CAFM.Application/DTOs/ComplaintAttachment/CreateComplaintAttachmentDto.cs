namespace CAFM.Application.DTOs.ComplaintAttachment
{
    public class CreateComplaintAttachmentDto
    {
        public Guid ComplaintId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}
