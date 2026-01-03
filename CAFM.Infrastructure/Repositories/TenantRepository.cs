using CAFM.Application.Interfaces.Repositories;
using CAFM.Domain.Entities;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly TenantAwareDbContext _context;

        public TenantRepository(TenantAwareDbContext context)
        {
            _context = context;
        }

        public async Task<Tenant?> GetByIdAsync(int id)
        {
            return await _context.Tenants
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        }

        public async Task<Tenant?> GetByCodeAsync(string code)
        {
            return await _context.Tenants
                .FirstOrDefaultAsync(t => t.Code == code && !t.IsDeleted);
        }

        public async Task<IEnumerable<Tenant>> GetAllAsync()
        {
            return await _context.Tenants
                .Where(t => !t.IsDeleted)
                .ToListAsync();
        }

        public async Task<Tenant> CreateAsync(Tenant tenant)
        {
            _ = _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync();
            return tenant;
        }

        public async Task<Tenant> UpdateAsync(Tenant tenant)
        {
            _ = _context.Tenants.Update(tenant);
            await _context.SaveChangesAsync();
            return tenant;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
            if (tenant == null) return false;

            tenant.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}