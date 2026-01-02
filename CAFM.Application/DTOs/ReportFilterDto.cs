using System;

namespace CAFM.Application.DTOs
{
    public class ReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? AssetId { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? LocationId { get; set; }
        public Guid? PriorityId { get; set; }
        public string? WorkOrderType { get; set; }
        public string? Status { get; set; }
    }
}