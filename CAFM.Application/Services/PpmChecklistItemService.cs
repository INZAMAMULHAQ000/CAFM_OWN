using AutoMapper;
using CAFM.Application.DTOs.Ppm;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class PpmChecklistItemService : IPpmChecklistItemService
    {
        private readonly IPpmChecklistItemRepository _repository;
        private readonly IPpmPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public PpmChecklistItemService(
            IPpmChecklistItemRepository repository,
            IPpmPlanRepository planRepository,
            IMapper mapper)
        {
            _repository = repository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<PpmChecklistItemResponseDto> AddAsync(Guid ppmPlanId, CreatePpmChecklistItemDto dto)
        {
            var plan = await _planRepository.GetByIdAsync(ppmPlanId);
            if (plan == null) throw new Exception("PPM Plan not found");

            var item = _mapper.Map<PpmChecklistItem>(dto);
            item.PpmPlanId = ppmPlanId;
            
            await _repository.AddAsync(item);
            return _mapper.Map<PpmChecklistItemResponseDto>(item);
        }

        public async Task UpdateAsync(UpdatePpmChecklistItemDto dto)
        {
            var item = await _repository.GetByIdAsync(dto.Id);
            if (item == null) throw new Exception("Checklist Item not found");

            _mapper.Map(dto, item);
            await _repository.UpdateAsync(item);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
