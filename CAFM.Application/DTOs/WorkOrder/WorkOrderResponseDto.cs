using CAFM.Application.DTOs.WorkOrderTask;
using CAFM.Application.DTOs.WorkOrderComment;
using CAFM.Application.DTOs.WorkOrderAttachment;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class WorkOrderResponseDto
    {
        public Guid Id { get; set; }
        public string WorkOrderNumber { get; set; } = string.Empty;
        public Guid? AssetId { get; set; }
        public string? AssetName { get; set; }
        public Guid LocationId { get; set; }
        public string? LocationName { get; set; }
        public WorkOrderType WorkOrderType { get; set; }
        public Guid PriorityId { get; set; }
        public string? PriorityName { get; set; }
        public Guid StatusId { get; set; }
        public string? StatusName { get; set; }
        public DateTime? SLAStartTime { get; set; }
        public DateTime? SLAEndTime { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        
        public ICollection<WorkOrderTaskResponseDto> Tasks { get; set; } = new List<WorkOrderTaskResponseDto>();
        public ICollection<WorkOrderCommentResponseDto> Comments { get; set; } = new List<WorkOrderCommentResponseDto>();
        public ICollection<WorkOrderAttachmentResponseDto> Attachments { get; set; } = new List<WorkOrderAttachmentResponseDto>();
    }
}
