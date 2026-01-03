using CAFM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Domain.Interfaces
{
    public interface IAlertRepository : IRepository<Alert>
    {
        Task<IEnumerable<Alert>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<Alert>> GetByPriorityAsync(int priority);
        Task<IEnumerable<Alert>> GetByStatusAsync(int status);
        Task<IEnumerable<Alert>> GetActiveAlertsAsync();
        Task<IEnumerable<Alert>> GetUnresolvedAlertsAsync();
    }
}