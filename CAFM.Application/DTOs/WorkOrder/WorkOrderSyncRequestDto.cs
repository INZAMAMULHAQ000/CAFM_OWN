using System;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class WorkOrderSyncRequestDto
    {
        public DateTime? LastSyncAt { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}