namespace CAFM.Application.DTOs.ComplaintAttachment
{
    public class ComplaintAttachmentResponseDto
    {
        public Guid Id { get; set; }
        public Guid ComplaintId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
