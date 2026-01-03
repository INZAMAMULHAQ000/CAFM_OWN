using AutoMapper;
using CAFM.Application.DTOs.PredictiveMaintenance;
using CAFM.Application.Interfaces.Repositories;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class AssetFailureService : IAssetFailureService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AssetFailureService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AssetFailureDto> GetByIdAsync(Guid id)
        {
            var failure = await _unitOfWork.AssetFailureRepository.GetByIdAsync(id);
            return _mapper.Map<AssetFailureDto>(failure);
        }

        public async Task<IEnumerable<AssetFailureDto>> GetAllAsync()
        {
            var failures = await _unitOfWork.AssetFailureRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AssetFailureDto>>(failures);
        }

        public async Task<IEnumerable<AssetFailureDto>> GetByAssetIdAsync(Guid assetId)
        {
            var failures = await _unitOfWork.AssetFailureRepository.GetByAssetIdAsync(assetId);
            return _mapper.Map<IEnumerable<AssetFailureDto>>(failures);
        }

        public async Task<IEnumerable<AssetFailureDto>> GetByWorkOrderIdAsync(Guid workOrderId)
        {
            var failures = await _unitOfWork.AssetFailureRepository.GetByWorkOrderIdAsync(workOrderId);
            return _mapper.Map<IEnumerable<AssetFailureDto>>(failures);
        }

        public async Task<AssetFailureDto> CreateAsync(CreateAssetFailureDto dto)
        {
            var failure = _mapper.Map<AssetFailure>(dto);
            failure.FailureDate = dto.FailureDate == default ? DateTime.UtcNow : dto.FailureDate;
            
            var createdFailure = await _unitOfWork.AssetFailureRepository.AddAsync(failure);
            await _unitOfWork.CompleteAsync();
            
            return _mapper.Map<AssetFailureDto>(createdFailure);
        }

        public async Task<AssetFailureDto> UpdateAsync(UpdateAssetFailureDto dto)
        {
            var existingFailure = await _unitOfWork.AssetFailureRepository.GetByIdAsync(dto.Id);
            if (existingFailure == null)
                throw new ArgumentException($"AssetFailure with ID {dto.Id} not found");

            _mapper.Map(dto, existingFailure);
            existingFailure.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.AssetFailureRepository.UpdateAsync(existingFailure);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<AssetFailureDto>(existingFailure);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var failure = await _unitOfWork.AssetFailureRepository.GetByIdAsync(id);
            if (failure == null)
                return false;

            await _unitOfWork.AssetFailureRepository.SoftDeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<IEnumerable<FailureHistoryDto>> GetFailureHistoryByAssetIdAsync(Guid assetId)
        {
            var failures = await _unitOfWork.AssetFailureRepository.GetByAssetIdAsync(assetId);
            var asset = await _unitOfWork.AssetRepository.GetByIdAsync(assetId);

            var failureHistoryDtos = failures.Select(failure => new FailureHistoryDto
            {
                Id = failure.Id,
                AssetId = failure.AssetId,
                AssetName = asset?.Name ?? string.Empty,
                AssetCode = asset?.AssetCode ?? string.Empty,
                FailureType = failure.FailureType,
                RootCause = failure.RootCause,
                DowntimeMinutes = failure.DowntimeMinutes,
                FailureDate = failure.FailureDate,
                Description = failure.Description,
                CreatedAt = failure.CreatedAt
            });

            return failureHistoryDtos;
        }
    }
}