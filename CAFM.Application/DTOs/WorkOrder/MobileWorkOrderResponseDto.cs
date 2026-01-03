using CAFM.Application.DTOs.WorkOrderTask;
using System;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class MobileWorkOrderResponseDto
    {
        public Guid Id { get; set; }
        public string WorkOrderNumber { get; set; } = string.Empty;
        public Guid? AssetId { get; set; }
        public string? AssetName { get; set; }
        public string? AssetCode { get; set; }
        public Guid LocationId { get; set; }
        public string? LocationName { get; set; }
        public int WorkOrderType { get; set; } // Using int instead of enum for mobile compatibility
        public Guid PriorityId { get; set; }
        public string? PriorityName { get; set; }
        public Guid StatusId { get; set; }
        public string? StatusName { get; set; }
        public DateTime? SLAStartTime { get; set; }
        public DateTime? SLAEndTime { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ClosedDate { get; set; }
        
        // Mobile-specific fields
        public string? TechnicianRemarks { get; set; }
        public TimeSpan? TimeSpent { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? PausedAt { get; set; }
        public bool IsPaused { get; set; }
        
        // Reduced collections for mobile
        public ICollection<MobileWorkOrderTaskResponseDto> Tasks { get; set; } = new List<MobileWorkOrderTaskResponseDto>();
        public int AttachmentCount { get; set; }
    }
}