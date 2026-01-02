using System;

namespace CAFM.Application.DTOs.Asset
{
    public class AssetAnalyticsDto
    {
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public double MtbfHours { get; set; } // Mean Time Between Failures
        public double MttrHours { get; set; } // Mean Time To Repair
        public decimal TotalMaintenanceCost { get; set; }
        public bool IsUnderAmc { get; set; }
        public int TotalBreakdowns { get; set; }
        public int TotalReactiveWorkOrders { get; set; }
        public int TotalPpmWorkOrders { get; set; }
        public int DowntimeHours { get; set; }
    }
}