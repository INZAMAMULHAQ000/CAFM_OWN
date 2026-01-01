using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Client;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IRepository<Client> _repository;
        private readonly IMapper _mapper;

        public ClientService(IRepository<Client> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClientResponseDto>> GetAllAsync()
        {
            var clients = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ClientResponseDto>>(clients);
        }

        public async Task<ClientResponseDto?> GetByIdAsync(Guid id)
        {
            var client = await _repository.GetByIdAsync(id);
            return _mapper.Map<ClientResponseDto>(client);
        }

        public async Task<ClientResponseDto> CreateAsync(CreateClientDto createDto)
        {
            var client = _mapper.Map<Client>(createDto);
            var createdClient = await _repository.AddAsync(client);
            return _mapper.Map<ClientResponseDto>(createdClient);
        }

        public async Task UpdateAsync(UpdateClientDto updateDto)
        {
            var client = await _repository.GetByIdAsync(updateDto.Id);
            if (client == null) throw new KeyNotFoundException("Client not found");

            _mapper.Map(updateDto, client);
            await _repository.UpdateAsync(client);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
