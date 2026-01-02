using System;

namespace CAFM.Application.DTOs.Dashboard
{
    public class DashboardMetricDto
    {
        public string Key { get; set; } = string.Empty;
        public object Value { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}