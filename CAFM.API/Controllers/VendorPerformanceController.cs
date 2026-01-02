using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class VendorPerformanceController : BaseApiController
    {
        private readonly IWorkOrderService _workOrderService;
        private readonly IVendorService _vendorService;

        public VendorPerformanceController(IWorkOrderService workOrderService, IVendorService vendorService)
        {
            _workOrderService = workOrderService;
            _vendorService = vendorService;
        }

        [HttpGet("vendor/{vendorId}")]
        public async Task<ActionResult<VendorPerformanceDto>> GetVendorPerformance(Guid vendorId)
        {
            // Get vendor to verify it exists
            var vendor = await _vendorService.GetByIdAsync(vendorId);
            if (vendor == null) return NotFound("Vendor not found");

            // Calculate performance metrics from WorkOrder data
            var workOrders = await _workOrderService.GetAllAsync();
            var vendorWorkOrders = workOrders.Where(wo => wo.VendorId == vendorId).ToList();

            var totalWorkOrders = vendorWorkOrders.Count;
            var closedWorkOrders = vendorWorkOrders.Where(wo => wo.ClosedDate.HasValue).ToList();
            
            // Calculate closed on time (SLA compliance)
            var closedOnTime = 0;
            var slaBreaches = 0;
            
            foreach (var wo in closedWorkOrders)
            {
                if (wo.SLAStartTime.HasValue && wo.SLAEndTime.HasValue && wo.ClosedDate.HasValue)
                {
                    if (wo.ClosedDate.Value <= wo.SLAEndTime.Value)
                    {
                        closedOnTime++;
                    }
                    else
                    {
                        slaBreaches++;
                    }
                }
            }

            var performance = new VendorPerformanceDto
            {
                VendorId = vendorId,
                VendorName = vendor.Name,
                TotalWorkOrders = totalWorkOrders,
                ClosedOnTime = closedOnTime,
                SlaBreaches = slaBreaches
            };

            return Ok(performance);
        }
    }

    public class VendorPerformanceDto
    {
        public Guid VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public int TotalWorkOrders { get; set; }
        public int ClosedOnTime { get; set; }
        public int SlaBreaches { get; set; }
        public double PerformanceRating => TotalWorkOrders > 0 ? (double)ClosedOnTime / TotalWorkOrders * 100 : 0;
    }
}