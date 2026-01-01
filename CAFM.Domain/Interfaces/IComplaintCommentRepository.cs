using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IComplaintCommentRepository : IRepository<ComplaintComment>
    {
        Task<IEnumerable<ComplaintComment>> GetCommentsByComplaintIdAsync(Guid complaintId);
    }
}
