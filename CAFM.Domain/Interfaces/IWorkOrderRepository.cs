using CAFM.Domain.Entities;
using System.Threading.Tasks;

namespace CAFM.Domain.Interfaces
{
    public interface IWorkOrderRepository : IRepository<WorkOrder>
    {
        Task<WorkOrder?> GetWorkOrderWithDetailsAsync(Guid id);
        Task<string?> GetLastWorkOrderNumberAsync();
        Task<IEnumerable<WorkOrder>> GetOverdueWorkOrdersAsync();
        Task<IEnumerable<WorkOrder>> GetByAssetIdAsync(Guid assetId);
    }
}
