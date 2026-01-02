using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Domain.Interfaces
{
    public interface IWorkOrderSpareRepository : IRepository<WorkOrderSpare>
    {
        Task<IEnumerable<WorkOrderSpare>> GetByWorkOrderAsync(Guid workOrderId);
        Task<IEnumerable<WorkOrderSpare>> GetBySparePartAsync(Guid sparePartId);
        Task<WorkOrderSpare?> GetByWorkOrderAndSparePartAsync(Guid workOrderId, Guid sparePartId);
    }
}