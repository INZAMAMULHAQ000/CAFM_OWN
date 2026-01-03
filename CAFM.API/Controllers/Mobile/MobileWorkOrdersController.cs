using CAFM.API.Extensions;
using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Mobile
{
    [ApiController]
    [Route("api/mobile/workorders")]
    [Authorize(Policy = "Technician")]
    public class MobileWorkOrdersController : BaseApiController
    {
        private readonly IMobileWorkOrderService _mobileWorkOrderService;

        public MobileWorkOrdersController(IMobileWorkOrderService mobileWorkOrderService)
        {
            _mobileWorkOrderService = mobileWorkOrderService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MobileWorkOrderResponseDto>>> GetMyWorkOrders()
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            var workOrders = await _mobileWorkOrderService.GetMyWorkOrdersAsync(technicianId.Value);
            return Ok(workOrders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MobileWorkOrderResponseDto>> GetById(Guid id)
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            var workOrder = await _mobileWorkOrderService.GetByIdAsync(id, technicianId.Value);
            if (workOrder == null)
            {
                return NotFound();
            }

            return Ok(workOrder);
        }

        [HttpPost("{id}/start")]
        public async Task<ActionResult<MobileWorkOrderResponseDto>> StartWorkOrder(Guid id, [FromBody] StartWorkOrderRequestDto request)
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            var workOrder = await _mobileWorkOrderService.StartWorkOrderAsync(id, technicianId.Value, request);
            if (workOrder == null)
            {
                return NotFound();
            }

            return Ok(workOrder);
        }

        [HttpPost("{id}/complete")]
        public async Task<ActionResult<MobileWorkOrderResponseDto>> CompleteWorkOrder(Guid id, [FromBody] CompleteWorkOrderRequestDto request)
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            var workOrder = await _mobileWorkOrderService.CompleteWorkOrderAsync(id, technicianId.Value, request);
            if (workOrder == null)
            {
                return NotFound();
            }

            return Ok(workOrder);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MobileWorkOrderResponseDto>> UpdateWorkOrder(Guid id, [FromBody] MobileUpdateWorkOrderDto request)
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            if (id != request.Id)
            {
                return BadRequest("ID in URL does not match ID in request body");
            }

            var workOrder = await _mobileWorkOrderService.UpdateWorkOrderAsync(id, technicianId.Value, request);
            if (workOrder == null)
            {
                return NotFound();
            }

            return Ok(workOrder);
        }

        [HttpPost("sync")]
        public async Task<ActionResult<WorkOrderSyncResponseDto>> SyncWorkOrders([FromBody] WorkOrderSyncRequestDto request)
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            var syncResult = await _mobileWorkOrderService.SyncWorkOrdersAsync(technicianId.Value, request);
            return Ok(syncResult);
        }
    }
}