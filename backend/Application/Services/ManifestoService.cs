using ProvaConnectSea.Api.Application.Interfaces;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Domain.Interfaces;

namespace ProvaConnectSea.Api.Application.Services
{
    public class ManifestoService : IManifestoService
    {
        private readonly IManifestoRepository _repository;

        public ManifestoService(IManifestoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Manifesto>> GetAllManifestosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Manifesto?> GetManifestoByIdAsync(int id)
        {
            if (id <= 0) return null;
            return await _repository.GetByIdAsync(id);
        }
    }
}