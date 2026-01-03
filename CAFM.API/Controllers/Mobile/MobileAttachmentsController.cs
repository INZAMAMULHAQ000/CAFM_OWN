using CAFM.API.Extensions;
using CAFM.Application.DTOs.WorkOrderAttachment;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Mobile
{
    [ApiController]
    [Route("api/mobile/attachments")]
    [Authorize(Policy = "Technician")]
    public class MobileAttachmentsController : BaseApiController
    {
        private readonly IMobileAttachmentService _mobileAttachmentService;

        public MobileAttachmentsController(IMobileAttachmentService mobileAttachmentService)
        {
            _mobileAttachmentService = mobileAttachmentService;
        }

        [HttpPost]
        public async Task<ActionResult> UploadAttachment([FromBody] UploadWorkOrderAttachmentRequestDto request)
        {
            var technicianId = User.GetUserId();
            if (technicianId == null)
            {
                return Unauthorized();
            }

            var success = await _mobileAttachmentService.UploadWorkOrderAttachmentAsync(request, technicianId.Value);
            if (!success)
            {
                return Forbid(); // Technician doesn't have access to this work order
            }

            return Ok(new { message = "Attachment uploaded successfully" });
        }
    }
}