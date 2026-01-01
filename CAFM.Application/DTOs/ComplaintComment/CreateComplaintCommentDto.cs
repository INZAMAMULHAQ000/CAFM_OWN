namespace CAFM.Application.DTOs.ComplaintComment
{
    public class CreateComplaintCommentDto
    {
        public Guid ComplaintId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
    }
}
