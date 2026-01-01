using CAFM.Application.DTOs.ComplaintComment;

namespace CAFM.Application.Interfaces.Services
{
    public interface IComplaintCommentService
    {
        Task<ComplaintCommentResponseDto> AddCommentAsync(CreateComplaintCommentDto createDto);
        Task<IEnumerable<ComplaintCommentResponseDto>> GetCommentsByComplaintIdAsync(Guid complaintId);
    }
}
