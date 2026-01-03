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
    public class AssetPredictiveSignalService : IAssetPredictiveSignalService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AssetPredictiveSignalService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AssetPredictiveSignalDto> GetByIdAsync(Guid id)
        {
            var signal = await _unitOfWork.AssetPredictiveSignalRepository.GetByIdAsync(id);
            return _mapper.Map<AssetPredictiveSignalDto>(signal);
        }

        public async Task<IEnumerable<AssetPredictiveSignalDto>> GetAllAsync()
        {
            var signals = await _unitOfWork.AssetPredictiveSignalRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AssetPredictiveSignalDto>>(signals);
        }

        public async Task<IEnumerable<AssetPredictiveSignalDto>> GetByAssetIdAsync(Guid assetId)
        {
            var signals = await _unitOfWork.AssetPredictiveSignalRepository.GetByAssetIdAsync(assetId);
            return _mapper.Map<IEnumerable<AssetPredictiveSignalDto>>(signals);
        }

        public async Task<AssetPredictiveSignalDto> GetLatestByAssetIdAsync(Guid assetId)
        {
            var signals = await _unitOfWork.AssetPredictiveSignalRepository.GetByAssetIdAsync(assetId);
            var latestSignal = signals.OrderByDescending(s => s.LastEvaluatedAt).FirstOrDefault();
            
            return _mapper.Map<AssetPredictiveSignalDto>(latestSignal);
        }

        public async Task<AssetPredictiveSignalDto> CreateAsync(CreateAssetPredictiveSignalDto dto)
        {
            var signal = _mapper.Map<AssetPredictiveSignal>(dto);
            signal.LastEvaluatedAt = DateTime.UtcNow;
            
            var createdSignal = await _unitOfWork.AssetPredictiveSignalRepository.AddAsync(signal);
            await _unitOfWork.CompleteAsync();
            
            return _mapper.Map<AssetPredictiveSignalDto>(createdSignal);
        }

        public async Task<AssetPredictiveSignalDto> UpdateAsync(UpdateAssetPredictiveSignalDto dto)
        {
            var existingSignal = await _unitOfWork.AssetPredictiveSignalRepository.GetByIdAsync(dto.Id);
            if (existingSignal == null)
                throw new ArgumentException($"AssetPredictiveSignal with ID {dto.Id} not found");

            _mapper.Map(dto, existingSignal);
            existingSignal.LastEvaluatedAt = DateTime.UtcNow;
            existingSignal.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.AssetPredictiveSignalRepository.UpdateAsync(existingSignal);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<AssetPredictiveSignalDto>(existingSignal);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var signal = await _unitOfWork.AssetPredictiveSignalRepository.GetByIdAsync(id);
            if (signal == null)
                return false;

            await _unitOfWork.AssetPredictiveSignalRepository.SoftDeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<IEnumerable<HighRiskAssetDto>> GetHighRiskAssetsAsync(int minRiskScore = 70)
        {
            var signals = await _unitOfWork.AssetPredictiveSignalRepository.GetAllAsync();
            var highRiskSignals = signals
                .Where(s => s.IsActive && s.AssetRiskScore >= minRiskScore)
                .GroupBy(s => s.AssetId)
                .Select(g => g.OrderByDescending(s => s.LastEvaluatedAt).First())
                .ToList();

            var assetIds = highRiskSignals.Select(s => s.AssetId).ToList();
            var allAssets = await _unitOfWork.AssetRepository.GetAllAsync();
            var assets = allAssets.Where(a => assetIds.Contains(a.Id)).ToList();

            var highRiskAssets = highRiskSignals.Select(signal =>
            {
                var asset = assets.FirstOrDefault(a => a.Id == signal.AssetId);
                return new HighRiskAssetDto
                {
                    AssetId = signal.AssetId,
                    AssetName = asset?.Name ?? string.Empty,
                    AssetCode = asset?.AssetCode ?? string.Empty,
                    AssetRiskScore = signal.AssetRiskScore,
                    FailureProbability = signal.FailureProbability,
                    LastEvaluatedAt = signal.LastEvaluatedAt
                };
            });

            return highRiskAssets;
        }

        public async Task<AssetPredictiveSignalDto> EvaluateAssetRiskAsync(Guid assetId)
        {
            // This is a placeholder implementation for future ML model integration
            // For now, it uses simple rule-based evaluation based on failure history and condition readings
            
            var asset = await _unitOfWork.AssetRepository.GetByIdAsync(assetId);
            if (asset == null)
                throw new ArgumentException($"Asset with ID {assetId} not found");

            // Get recent failures (last 30 days)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            var recentFailures = await _unitOfWork.AssetFailureRepository.GetByAssetIdAsync(assetId);
            var recentFailureCount = recentFailures.Count(f => f.FailureDate >= thirtyDaysAgo);

            // Get recent condition readings
            var recentReadings = await _unitOfWork.AssetConditionReadingRepository.GetByAssetIdAsync(assetId);
            var recentReadingCount = recentReadings.Count(r => r.RecordedAt >= thirtyDaysAgo);

            // Calculate risk score based on failure history and condition readings
            var riskScore = 0;
            var failureProbability = 0.0;

            // Base risk from recent failures (0-40 points)
            riskScore += Math.Min(recentFailureCount * 10, 40);

            // Additional risk factors can be added here based on condition readings
            // For example, if temperature readings are consistently high, add to risk

            // Calculate failure probability (0.0 - 1.0)
            failureProbability = Math.Min(riskScore / 100.0, 1.0);

            // Create or update the predictive signal
            var existingSignal = await GetLatestByAssetIdAsync(assetId);
            if (existingSignal != null)
            {
                var updateDto = new UpdateAssetPredictiveSignalDto
                {
                    Id = existingSignal.Id,
                    AssetRiskScore = riskScore,
                    FailureProbability = failureProbability,
                    Recommendations = $"Asset has {recentFailureCount} failures in the last 30 days. Monitor closely.",
                    IsActive = true
                };
                
                return await UpdateAsync(updateDto);
            }
            else
            {
                var createDto = new CreateAssetPredictiveSignalDto
                {
                    AssetId = assetId,
                    AssetRiskScore = riskScore,
                    FailureProbability = failureProbability,
                    EvaluationMethod = "Rule-based evaluation",
                    Recommendations = $"Asset has {recentFailureCount} failures in the last 30 days. Monitor closely."
                };
                
                return await CreateAsync(createDto);
            }
        }
    }
}