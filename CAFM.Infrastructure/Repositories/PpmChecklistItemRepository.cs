using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class PpmChecklistItemRepository : Repository<PpmChecklistItem>, IPpmChecklistItemRepository
    {
        public PpmChecklistItemRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
