using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class SpareCategoryRepository : Repository<SpareCategory>, ISpareCategoryRepository
    {
        public SpareCategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}