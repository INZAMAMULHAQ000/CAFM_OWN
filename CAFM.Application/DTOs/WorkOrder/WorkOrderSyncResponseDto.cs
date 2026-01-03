using System;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class WorkOrderSyncResponseDto
    {
        public IEnumerable<MobileWorkOrderResponseDto> WorkOrders { get; set; } = new List<MobileWorkOrderResponseDto>();
        public DateTime LastSyncAt { get; set; } = DateTime.UtcNow;
        public bool HasMore { get; set; }
        public int TotalCount { get; set; }
    }
}