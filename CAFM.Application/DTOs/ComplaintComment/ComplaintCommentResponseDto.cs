namespace CAFM.Application.DTOs.ComplaintComment
{
    public class ComplaintCommentResponseDto
    {
        public Guid Id { get; set; }
        public Guid ComplaintId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
