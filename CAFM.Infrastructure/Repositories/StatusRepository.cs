using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class StatusRepository : Repository<Status>, IStatusRepository
    {
        public StatusRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
