using CAFM.Application.DTOs.ComplaintAttachment;
using CAFM.Application.DTOs.ComplaintComment;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Complaint
{
    public class ComplaintResponseDto
    {
        public Guid Id { get; set; }
        public string ComplaintNumber { get; set; } = string.Empty;
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterContact { get; set; } = string.Empty;
        public string? RequesterEmail { get; set; }
        public Guid LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public Guid? AssetId { get; set; }
        public string? AssetName { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid PriorityId { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public Guid StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public Guid? WorkOrderId { get; set; }
        public string? WorkOrderNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public List<ComplaintCommentResponseDto> Comments { get; set; } = new();
        public List<ComplaintAttachmentResponseDto> Attachments { get; set; } = new();
    }
}
