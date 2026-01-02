using System;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class VendorRepository : Repository<Vendor>, IVendorRepository
    {
        public VendorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Vendor?> GetByVendorCodeAsync(string vendorCode)
        {
            return await _dbSet.FirstOrDefaultAsync(v => v.VendorCode == vendorCode && !v.IsDeleted);
        }
    }
}