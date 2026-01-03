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
    public class AssetConditionReadingService : IAssetConditionReadingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AssetConditionReadingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AssetConditionReadingDto> GetByIdAsync(Guid id)
        {
            var reading = await _unitOfWork.AssetConditionReadingRepository.GetByIdAsync(id);
            return _mapper.Map<AssetConditionReadingDto>(reading);
        }

        public async Task<IEnumerable<AssetConditionReadingDto>> GetAllAsync()
        {
            var readings = await _unitOfWork.AssetConditionReadingRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AssetConditionReadingDto>>(readings);
        }

        public async Task<IEnumerable<AssetConditionReadingDto>> GetByAssetIdAsync(Guid assetId)
        {
            var readings = await _unitOfWork.AssetConditionReadingRepository.GetByAssetIdAsync(assetId);
            return _mapper.Map<IEnumerable<AssetConditionReadingDto>>(readings);
        }

        public async Task<IEnumerable<AssetConditionReadingDto>> GetByAssetIdAndParameterAsync(Guid assetId, string parameter)
        {
            var readings = await _unitOfWork.AssetConditionReadingRepository.GetByAssetIdAndParameterAsync(assetId, parameter);
            return _mapper.Map<IEnumerable<AssetConditionReadingDto>>(readings);
        }

        public async Task<IEnumerable<AssetConditionReadingDto>> GetByAssetIdAndDateRangeAsync(Guid assetId, DateTime startDate, DateTime endDate)
        {
            var readings = await _unitOfWork.AssetConditionReadingRepository.GetByAssetIdAndDateRangeAsync(assetId, startDate, endDate);
            return _mapper.Map<IEnumerable<AssetConditionReadingDto>>(readings);
        }

        public async Task<AssetConditionReadingDto> CreateAsync(CreateAssetConditionReadingDto dto)
        {
            var reading = _mapper.Map<AssetConditionReading>(dto);
            reading.RecordedAt = dto.RecordedAt ?? DateTime.UtcNow;
            
            var createdReading = await _unitOfWork.AssetConditionReadingRepository.AddAsync(reading);
            await _unitOfWork.CompleteAsync();
            
            return _mapper.Map<AssetConditionReadingDto>(createdReading);
        }

        public async Task<AssetConditionReadingDto> UpdateAsync(UpdateAssetConditionReadingDto dto)
        {
            var existingReading = await _unitOfWork.AssetConditionReadingRepository.GetByIdAsync(dto.Id);
            if (existingReading == null)
                throw new ArgumentException($"AssetConditionReading with ID {dto.Id} not found");

            existingReading.Value = dto.Value;
            existingReading.Notes = dto.Notes;
            existingReading.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.AssetConditionReadingRepository.UpdateAsync(existingReading);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<AssetConditionReadingDto>(existingReading);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var reading = await _unitOfWork.AssetConditionReadingRepository.GetByIdAsync(id);
            if (reading == null)
                return false;

            await _unitOfWork.AssetConditionReadingRepository.SoftDeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<double> GetLatestValueByAssetIdAndParameterAsync(Guid assetId, string parameter)
        {
            var readings = await _unitOfWork.AssetConditionReadingRepository.GetByAssetIdAndParameterAsync(assetId, parameter);
            var latestReading = readings.OrderByDescending(r => r.RecordedAt).FirstOrDefault();
            
            return latestReading?.Value ?? 0.0;
        }
    }
}