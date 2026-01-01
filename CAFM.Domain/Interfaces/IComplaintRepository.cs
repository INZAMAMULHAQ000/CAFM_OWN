using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IComplaintRepository : IRepository<Complaint>
    {
        Task<Complaint?> GetComplaintWithDetailsAsync(Guid id);
        Task<IEnumerable<Complaint>> GetComplaintsByLocationAsync(Guid locationId);
        Task<IEnumerable<Complaint>> GetComplaintsByStatusAsync(Guid statusId);
        Task<string?> GetLastComplaintNumberAsync();
    }
}
