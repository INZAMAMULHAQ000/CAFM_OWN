using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class WorkOrderTaskRepository : Repository<WorkOrderTask>, IWorkOrderTaskRepository
    {
        public WorkOrderTaskRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
