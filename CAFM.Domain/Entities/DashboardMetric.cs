using System;

namespace CAFM.Domain.Entities
{
    public class DashboardMetric
    {
        public string Key { get; set; } = string.Empty;
        public object Value { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}