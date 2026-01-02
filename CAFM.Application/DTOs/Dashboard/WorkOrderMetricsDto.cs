using System;

namespace CAFM.Application.DTOs.Dashboard
{
    public class WorkOrderMetricsDto
    {
        public int OpenCount { get; set; }
        public int ClosedCount { get; set; }
        public double SlaCompliancePercentage { get; set; }
        public int PpmCount { get; set; }
        public int ReactiveCount { get; set; }
        public int TotalCount { get; set; }
    }
}