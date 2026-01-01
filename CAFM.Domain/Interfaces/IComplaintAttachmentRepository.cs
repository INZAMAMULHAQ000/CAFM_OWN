using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IComplaintAttachmentRepository : IRepository<ComplaintAttachment>
    {
        Task<IEnumerable<ComplaintAttachment>> GetAttachmentsByComplaintIdAsync(Guid complaintId);
    }
}
