using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Site;

namespace CAFM.Application.Interfaces.Services
{
    public interface ISiteService
    {
        Task<IEnumerable<SiteResponseDto>> GetAllAsync();
        Task<SiteResponseDto?> GetByIdAsync(Guid id);
        Task<SiteResponseDto> CreateAsync(CreateSiteDto createDto);
        Task UpdateAsync(UpdateSiteDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
