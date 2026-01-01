using CAFM.Application.DTOs.ComplaintAttachment;

namespace CAFM.Application.Interfaces.Services
{
    public interface IComplaintAttachmentService
    {
        Task<ComplaintAttachmentResponseDto> AddAttachmentAsync(CreateComplaintAttachmentDto createDto);
        Task<IEnumerable<ComplaintAttachmentResponseDto>> GetAttachmentsByComplaintIdAsync(Guid complaintId);
    }
}
