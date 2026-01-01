using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class WorkOrderAttachmentRepository : Repository<WorkOrderAttachment>, IWorkOrderAttachmentRepository
    {
        public WorkOrderAttachmentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
