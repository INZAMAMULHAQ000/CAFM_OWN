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
    public class AlertService : IAlertService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AlertService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AlertDto> GetByIdAsync(Guid id)
        {
            var alert = await _unitOfWork.AlertRepository.GetByIdAsync(id);
            return _mapper.Map<AlertDto>(alert);
        }

        public async Task<IEnumerable<AlertDto>> GetAllAsync()
        {
            var alerts = await _unitOfWork.AlertRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AlertDto>>(alerts);
        }

        public async Task<IEnumerable<AlertDto>> GetByAssetIdAsync(Guid assetId)
        {
            var alerts = await _unitOfWork.AlertRepository.GetByAssetIdAsync(assetId);
            return _mapper.Map<IEnumerable<AlertDto>>(alerts);
        }

        public async Task<IEnumerable<AlertDto>> GetByPriorityAsync(int priority)
        {
            var alerts = await _unitOfWork.AlertRepository.GetByPriorityAsync(priority);
            return _mapper.Map<IEnumerable<AlertDto>>(alerts);
        }

        public async Task<IEnumerable<AlertDto>> GetByStatusAsync(int status)
        {
            var alerts = await _unitOfWork.AlertRepository.GetByStatusAsync(status);
            return _mapper.Map<IEnumerable<AlertDto>>(alerts);
        }

        public async Task<AlertDto> CreateAsync(CreateAlertDto dto)
        {
            var alert = _mapper.Map<Alert>(dto);
            alert.Status = AlertStatus.New; // Default to New status
            
            var createdAlert = await _unitOfWork.AlertRepository.AddAsync(alert);
            await _unitOfWork.CompleteAsync();
            
            return _mapper.Map<AlertDto>(createdAlert);
        }

        public async Task<AlertDto> UpdateAsync(UpdateAlertDto dto)
        {
            var existingAlert = await _unitOfWork.AlertRepository.GetByIdAsync(dto.Id);
            if (existingAlert == null)
                throw new ArgumentException($"Alert with ID {dto.Id} not found");

            existingAlert.Status = (AlertStatus)dto.Status;
            existingAlert.ResolutionNotes = dto.ResolutionNotes;
            existingAlert.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.AlertRepository.UpdateAsync(existingAlert);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<AlertDto>(existingAlert);
        }

        public async Task<AlertDto> ResolveAsync(ResolveAlertDto dto)
        {
            var existingAlert = await _unitOfWork.AlertRepository.GetByIdAsync(dto.Id);
            if (existingAlert == null)
                throw new ArgumentException($"Alert with ID {dto.Id} not found");

            existingAlert.Status = AlertStatus.Resolved;
            existingAlert.ResolvedAt = DateTime.UtcNow;
            existingAlert.ResolutionNotes = dto.ResolutionNotes;
            existingAlert.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.AlertRepository.UpdateAsync(existingAlert);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<AlertDto>(existingAlert);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var alert = await _unitOfWork.AlertRepository.GetByIdAsync(id);
            if (alert == null)
                return false;

            await _unitOfWork.AlertRepository.SoftDeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<IEnumerable<AlertDto>> GetActiveAlertsAsync()
        {
            var alerts = await _unitOfWork.AlertRepository.GetActiveAlertsAsync();
            return _mapper.Map<IEnumerable<AlertDto>>(alerts);
        }

        public async Task<IEnumerable<AlertDto>> GetUnresolvedAlertsAsync()
        {
            var alerts = await _unitOfWork.AlertRepository.GetUnresolvedAlertsAsync();
            return _mapper.Map<IEnumerable<AlertDto>>(alerts);
        }
    }
}