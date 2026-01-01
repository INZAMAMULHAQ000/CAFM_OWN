using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.AssetWarranty;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class AssetWarrantyService : IAssetWarrantyService
    {
        private readonly IRepository<AssetWarranty> _repository;
        private readonly IMapper _mapper;

        public AssetWarrantyService(IRepository<AssetWarranty> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AssetWarrantyResponseDto>> GetByAssetIdAsync(Guid assetId)
        {
            var warranties = await _repository.FindAsync(w => w.AssetId == assetId);
            return _mapper.Map<IEnumerable<AssetWarrantyResponseDto>>(warranties);
        }

        public async Task<AssetWarrantyResponseDto?> GetByIdAsync(Guid id)
        {
            var warranty = await _repository.GetByIdAsync(id);
            return _mapper.Map<AssetWarrantyResponseDto>(warranty);
        }

        public async Task<AssetWarrantyResponseDto> CreateAsync(CreateAssetWarrantyDto createDto)
        {
            var warranty = _mapper.Map<AssetWarranty>(createDto);
            var createdWarranty = await _repository.AddAsync(warranty);
            return _mapper.Map<AssetWarrantyResponseDto>(createdWarranty);
        }

        public async Task UpdateAsync(UpdateAssetWarrantyDto updateDto)
        {
            var warranty = await _repository.GetByIdAsync(updateDto.Id);
            if (warranty == null) throw new KeyNotFoundException("AssetWarranty not found");

            _mapper.Map(updateDto, warranty);
            await _repository.UpdateAsync(warranty);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
