using System;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IVendorRepository : IRepository<Vendor>
    {
        Task<Vendor?> GetByVendorCodeAsync(string vendorCode);
    }
}