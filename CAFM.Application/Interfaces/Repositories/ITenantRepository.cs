using CAFM.Domain.Entities;

namespace CAFM.Application.Interfaces.Repositories
{
    public interface ITenantRepository
    {
        Task<Tenant?> GetByIdAsync(int id);
        Task<Tenant?> GetByCodeAsync(string code);
        Task<IEnumerable<Tenant>> GetAllAsync();
        Task<Tenant> CreateAsync(Tenant tenant);
        Task<Tenant> UpdateAsync(Tenant tenant);
        Task<bool> DeleteAsync(int id);
    }
}