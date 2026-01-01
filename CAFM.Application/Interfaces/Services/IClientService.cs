using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Client;

namespace CAFM.Application.Interfaces.Services
{
    public interface IClientService
    {
        Task<IEnumerable<ClientResponseDto>> GetAllAsync();
        Task<ClientResponseDto?> GetByIdAsync(Guid id);
        Task<ClientResponseDto> CreateAsync(CreateClientDto createDto);
        Task UpdateAsync(UpdateClientDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
