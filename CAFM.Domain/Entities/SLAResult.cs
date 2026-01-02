using System;

namespace CAFM.Domain.Entities
{
    public class SLAResult
    {
        public Guid WorkOrderId { get; set; }
        public string WorkOrderNumber { get; set; } = string.Empty;
        public Guid? AssetId { get; set; }
        public string? AssetName { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public int ResponseTimeMinutes { get; set; }
        public int ResolutionTimeMinutes { get; set; }
        public int SlaResponseThresholdMinutes { get; set; }
        public int SlaResolutionThresholdMinutes { get; set; }
        public bool IsResponseBreached { get; set; }
        public bool IsResolutionBreached { get; set; }
        public int BreachDurationMinutes { get; set; }
    }
}