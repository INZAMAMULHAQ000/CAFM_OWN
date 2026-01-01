namespace CAFM.Application.DTOs.Ppm
{
    public class PpmComplianceReportDto
    {
        public int TotalSchedules { get; set; }
        public int CompletedSchedules { get; set; }
        public int PendingSchedules { get; set; }
        public double CompliancePercentage { get; set; }
    }
}
