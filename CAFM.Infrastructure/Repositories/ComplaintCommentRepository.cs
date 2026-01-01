using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class ComplaintCommentRepository : Repository<ComplaintComment>, IComplaintCommentRepository
    {
        public ComplaintCommentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ComplaintComment>> GetCommentsByComplaintIdAsync(Guid complaintId)
        {
            return await _context.ComplaintComments
                .Where(c => c.ComplaintId == complaintId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }
    }
}
