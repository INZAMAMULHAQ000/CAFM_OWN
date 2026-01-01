using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class ComplaintRepository : Repository<Complaint>, IComplaintRepository
    {
        public ComplaintRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Complaint?> GetComplaintWithDetailsAsync(Guid id)
        {
            return await _context.Complaints
                .Include(c => c.Location)
                .Include(c => c.Asset)
                .Include(c => c.Status)
                .Include(c => c.Priority)
                .Include(c => c.WorkOrder)
                .Include(c => c.Comments)
                .Include(c => c.Attachments)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Complaint>> GetComplaintsByLocationAsync(Guid locationId)
        {
            return await _context.Complaints
                .Include(c => c.Status)
                .Include(c => c.Priority)
                .Where(c => c.LocationId == locationId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Complaint>> GetComplaintsByStatusAsync(Guid statusId)
        {
            return await _context.Complaints
                 .Include(c => c.Location)
                 .Include(c => c.Priority)
                .Where(c => c.StatusId == statusId)
                .ToListAsync();
        }

        public async Task<string?> GetLastComplaintNumberAsync()
        {
            return await _context.Complaints
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => c.ComplaintNumber)
                .FirstOrDefaultAsync();
        }
    }
}
