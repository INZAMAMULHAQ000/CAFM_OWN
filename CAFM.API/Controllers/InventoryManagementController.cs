using CAFM.Application.DTOs.InventoryStock;
using CAFM.Application.DTOs.WorkOrderSpare;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    [Route("api/inventory-management")]
    public class InventoryManagementController : BaseApiController
    {
        private readonly IInventoryManagementService _inventoryManagementService;
        private readonly IInventoryStockService _inventoryStockService;

        public InventoryManagementController(
            IInventoryManagementService inventoryManagementService,
            IInventoryStockService inventoryStockService)
        {
            _inventoryManagementService = inventoryManagementService;
            _inventoryStockService = inventoryStockService;
        }

        // Issue spare to WorkOrder
        [HttpPost("issue-spare")]
        public async Task<ActionResult<WorkOrderSpareResponseDto>> IssueSpareToWorkOrder(
            [FromBody] IssueSpareRequest request)
        {
            var result = await _inventoryManagementService.IssueSpareToWorkOrderAsync(
                request.WorkOrderId, 
                request.SparePartId, 
                request.Quantity, 
                request.Remarks);
            return Ok(result);
        }

        // Return spare from WorkOrder
        [HttpPost("return-spare")]
        public async Task<ActionResult<WorkOrderSpareResponseDto>> ReturnSpareFromWorkOrder(
            [FromBody] ReturnSpareRequest request)
        {
            var result = await _inventoryManagementService.ReturnSpareFromWorkOrderAsync(
                request.WorkOrderId, 
                request.SparePartId, 
                request.Quantity, 
                request.Remarks);
            return Ok(result);
        }

        // Get stock by Location
        [HttpGet("stock-by-location/{locationId}")]
        public async Task<ActionResult<IEnumerable<InventoryStockResponseDto>>> GetStockByLocation(Guid locationId)
        {
            var stocks = await _inventoryStockService.GetStockByLocationAsync(locationId);
            return Ok(stocks);
        }

        // Get low stock alerts
        [HttpGet("low-stock-alerts")]
        public async Task<ActionResult<IEnumerable<InventoryStockResponseDto>>> GetLowStockAlerts()
        {
            var lowStockItems = await _inventoryStockService.GetLowStockItemsAsync();
            return Ok(lowStockItems);
        }

        // Get spare consumption by WorkOrder
        [HttpGet("consumption-by-workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderSpareResponseDto>>> GetSpareConsumptionByWorkOrder(Guid workOrderId)
        {
            var consumption = await _inventoryManagementService.GetSpareConsumptionByWorkOrderAsync(workOrderId);
            return Ok(consumption);
        }
    }

    public class IssueSpareRequest
    {
        public Guid WorkOrderId { get; set; }
        public Guid SparePartId { get; set; }
        public int Quantity { get; set; }
        public string? Remarks { get; set; }
    }

    public class ReturnSpareRequest
    {
        public Guid WorkOrderId { get; set; }
        public Guid SparePartId { get; set; }
        public int Quantity { get; set; }
        public string? Remarks { get; set; }
    }
}