using System;

namespace CAFM.Application.DTOs.Vendor
{
    public class VendorPerformanceDto
    {
        public Guid VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public double SlaCompliancePercentage { get; set; }
        public double AvgResponseTimeHours { get; set; }
        public double AvgResolutionTimeHours { get; set; }
        public int RepeatFailures { get; set; }
        public decimal TotalCost { get; set; }
        public int WorkOrderCount { get; set; }
    }
}