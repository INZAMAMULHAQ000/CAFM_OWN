using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Vendor;

namespace CAFM.Application.Interfaces.Services
{
    public interface IVendorService
    {
        Task<IEnumerable<VendorResponseDto>> GetAllAsync();
        Task<VendorResponseDto?> GetByIdAsync(Guid id);
        Task<VendorResponseDto> CreateAsync(CreateVendorDto createDto);
        Task UpdateAsync(UpdateVendorDto updateDto);
        Task DeleteAsync(Guid id);
        Task<VendorResponseDto?> GetByVendorCodeAsync(string vendorCode);
    }
}