using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class ComplaintAttachmentRepository : Repository<ComplaintAttachment>, IComplaintAttachmentRepository
    {
        public ComplaintAttachmentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ComplaintAttachment>> GetAttachmentsByComplaintIdAsync(Guid complaintId)
        {
            return await _context.ComplaintAttachments
                .Where(c => c.ComplaintId == complaintId)
                .ToListAsync();
        }
    }
}
