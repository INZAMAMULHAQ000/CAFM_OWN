using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Inventory;
using CAFM.Application.DTOs.Vendor;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAnalyticsService
    {
        Task<IEnumerable<AssetAnalyticsDto>> GetAssetAnalyticsAsync(ReportFilterDto filter);
        Task<IEnumerable<VendorPerformanceDto>> GetVendorAnalyticsAsync(ReportFilterDto filter);
        Task<IEnumerable<InventoryAnalyticsDto>> GetInventoryAnalyticsAsync(ReportFilterDto filter);
        Task<AssetAnalyticsDto> GetAssetAnalyticsByIdAsync(Guid assetId, ReportFilterDto filter);
        Task<VendorPerformanceDto> GetVendorAnalyticsByIdAsync(Guid vendorId, ReportFilterDto filter);
        Task<InventoryAnalyticsDto> GetInventoryAnalyticsByIdAsync(Guid sparePartId, ReportFilterDto filter);
    }
}