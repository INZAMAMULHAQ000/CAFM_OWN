using CAFM.Application.DTOs.Complaint;

namespace CAFM.Application.Interfaces.Services
{
    public interface IComplaintService
    {
        Task<ComplaintResponseDto> CreateComplaintAsync(CreateComplaintDto createComplaintDto);
        Task UpdateComplaintAsync(UpdateComplaintDto updateComplaintDto);
        Task<ComplaintResponseDto?> GetComplaintByIdAsync(Guid id);
        Task<IEnumerable<ComplaintResponseDto>> GetAllComplaintsAsync();
        Task DeleteComplaintAsync(Guid id);
        
        Task<Guid> CreateWorkOrderFromComplaintAsync(Guid complaintId, Guid createdByUserId);
        
        Task<IEnumerable<ComplaintResponseDto>> GetComplaintsByLocationAsync(Guid locationId);
        Task<IEnumerable<ComplaintResponseDto>> GetComplaintsByStatusAsync(Guid statusId);
        Task<IEnumerable<ComplaintResponseDto>> GetComplaintsWithoutWorkOrderAsync();
        Task<IEnumerable<ComplaintResponseDto>> GetComplaintsWithWorkOrderAsync();
    }
}
