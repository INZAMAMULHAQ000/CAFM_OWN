using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Sla;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface ISlaService
    {
        Task<IEnumerable<SlaReportDto>> GetSlaReportAsync(ReportFilterDto filter);
        Task<double> GetSlaCompliancePercentageAsync(ReportFilterDto filter);
        Task<SlaReportDto> GetSlaForWorkOrderAsync(Guid workOrderId);
        Task<IEnumerable<SlaReportDto>> GetBreachedSlaReportAsync(ReportFilterDto filter);
    }
}