using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class WorkOrderCommentRepository : Repository<WorkOrderComment>, IWorkOrderCommentRepository
    {
        public WorkOrderCommentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
