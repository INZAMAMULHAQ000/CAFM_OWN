using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class BackgroundJobRepository : Repository<BackgroundJob>, IBackgroundJobRepository
    {
        public BackgroundJobRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}