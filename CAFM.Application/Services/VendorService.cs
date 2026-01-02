using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repository;
        private readonly IMapper _mapper;

        public VendorService(IVendorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<VendorResponseDto>> GetAllAsync()
        {
            var vendors = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<VendorResponseDto>>(vendors);
        }

        public async Task<VendorResponseDto?> GetByIdAsync(Guid id)
        {
            var vendor = await _repository.GetByIdAsync(id);
            if (vendor == null) return null;

            return _mapper.Map<VendorResponseDto>(vendor);
        }

        public async Task<VendorResponseDto> CreateAsync(CreateVendorDto createDto)
        {
            // Check uniqueness of VendorCode
            var existing = await _repository.GetByVendorCodeAsync(createDto.VendorCode);
            if (existing != null)
            {
                throw new InvalidOperationException($"Vendor with code {createDto.VendorCode} already exists.");
            }

            var vendor = _mapper.Map<Vendor>(createDto);
            var createdVendor = await _repository.AddAsync(vendor);

            return _mapper.Map<VendorResponseDto>(createdVendor);
        }

        public async Task UpdateAsync(UpdateVendorDto updateDto)
        {
            var vendor = await _repository.GetByIdAsync(updateDto.Id);
            if (vendor == null) throw new KeyNotFoundException("Vendor not found");

            // Check uniqueness of VendorCode if changed
            if (vendor.VendorCode != updateDto.VendorCode)
            {
                var existing = await _repository.GetByVendorCodeAsync(updateDto.VendorCode);
                if (existing != null)
                {
                    throw new InvalidOperationException($"Vendor with code {updateDto.VendorCode} already exists.");
                }
            }

            _mapper.Map(updateDto, vendor);
            await _repository.UpdateAsync(vendor);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<VendorResponseDto?> GetByVendorCodeAsync(string vendorCode)
        {
            var vendor = await _repository.GetByVendorCodeAsync(vendorCode);
            if (vendor == null) return null;

            return _mapper.Map<VendorResponseDto>(vendor);
        }
    }
}