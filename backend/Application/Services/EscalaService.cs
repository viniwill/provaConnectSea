using ProvaConnectSea.Api.Application.Interfaces;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Domain.Interfaces;

namespace ProvaConnectSea.Api.Application.Services
{
    public class EscalaService : IEscalaService
    {
        private readonly IEscalaRepository _repository;

        public EscalaService(IEscalaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Escala>> GetAllEscalasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Escala?> GetEscalaByIdAsync(int id)
        {
            if (id <= 0) return null;
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Escala>> GetEscalasByNavioAsync(string navio)
        {
            if (string.IsNullOrWhiteSpace(navio)) return Enumerable.Empty<Escala>();
            return await _repository.GetByNavioAsync(navio);
        }
    }
}