using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Domain.Interfaces
{
    public interface ISparePartRepository : IRepository<SparePart>
    {
        Task<SparePart?> GetByPartCodeAsync(string partCode);
        Task<IEnumerable<SparePart>> GetActiveSparePartsAsync();
        Task<IEnumerable<SparePart>> GetSparePartsByCategoryAsync(Guid categoryId);
    }
}