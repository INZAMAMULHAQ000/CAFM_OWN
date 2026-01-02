using System;

namespace CAFM.Application.DTOs.Asset
{
    public class AssetDowntimeRankingDto
    {
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public int DowntimeHours { get; set; }
        public int TotalBreakdowns { get; set; }
        public double AvgDowntimePerBreakdownHours { get; set; }
    }
}