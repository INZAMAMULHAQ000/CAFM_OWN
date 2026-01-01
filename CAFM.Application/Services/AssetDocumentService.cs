using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.AssetDocument;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class AssetDocumentService : IAssetDocumentService
    {
        private readonly IRepository<AssetDocument> _repository;
        private readonly IMapper _mapper;

        public AssetDocumentService(IRepository<AssetDocument> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AssetDocumentResponseDto>> GetByAssetIdAsync(Guid assetId)
        {
            var documents = await _repository.FindAsync(d => d.AssetId == assetId);
            return _mapper.Map<IEnumerable<AssetDocumentResponseDto>>(documents);
        }

        public async Task<AssetDocumentResponseDto?> GetByIdAsync(Guid id)
        {
            var document = await _repository.GetByIdAsync(id);
            return _mapper.Map<AssetDocumentResponseDto>(document);
        }

        public async Task<AssetDocumentResponseDto> CreateAsync(CreateAssetDocumentDto createDto)
        {
            var document = _mapper.Map<AssetDocument>(createDto);
            var createdDocument = await _repository.AddAsync(document);
            return _mapper.Map<AssetDocumentResponseDto>(createdDocument);
        }

        public async Task UpdateAsync(UpdateAssetDocumentDto updateDto)
        {
            var document = await _repository.GetByIdAsync(updateDto.Id);
            if (document == null) throw new KeyNotFoundException("AssetDocument not found");

            _mapper.Map(updateDto, document);
            await _repository.UpdateAsync(document);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
