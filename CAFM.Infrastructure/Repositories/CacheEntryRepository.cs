using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class CacheEntryRepository : Repository<CacheEntry>, ICacheEntryRepository
    {
        public CacheEntryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}