using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Site;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class SiteService : ISiteService
    {
        private readonly IRepository<Site> _repository;
        private readonly IMapper _mapper;

        public SiteService(IRepository<Site> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SiteResponseDto>> GetAllAsync()
        {
            var sites = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SiteResponseDto>>(sites);
        }

        public async Task<SiteResponseDto?> GetByIdAsync(Guid id)
        {
            var site = await _repository.GetByIdAsync(id);
            return _mapper.Map<SiteResponseDto>(site);
        }

        public async Task<SiteResponseDto> CreateAsync(CreateSiteDto createDto)
        {
            var site = _mapper.Map<Site>(createDto);
            var createdSite = await _repository.AddAsync(site);
            return _mapper.Map<SiteResponseDto>(createdSite);
        }

        public async Task UpdateAsync(UpdateSiteDto updateDto)
        {
            var site = await _repository.GetByIdAsync(updateDto.Id);
            if (site == null) throw new KeyNotFoundException("Site not found");

            _mapper.Map(updateDto, site);
            await _repository.UpdateAsync(site);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
