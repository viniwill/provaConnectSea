using ProvaConnectSea.Api.Application.Interfaces;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Domain.Interfaces;

namespace ProvaConnectSea.Api.Application.Services
{
    public class ManifestoEscalaService : IManifestoEscalaService
    {
        private readonly IManifestoEscalaRepository _repository;

        public ManifestoEscalaService(IManifestoEscalaRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> VincularManifestoEscalasAsync(int manifestoId, List<int> escalaIds, string usuario = "Sistema")
        {
            if (manifestoId <= 0 || !escalaIds.Any()) return false;
            
            return await _repository.VincularAsync(manifestoId, escalaIds, usuario);
        }

        public async Task<List<ManifestoEscala>> GetVinculacoesByManifestoAsync(int manifestoId)
        {
            if (manifestoId <= 0) return new List<ManifestoEscala>();
            
            return await _repository.GetVinculacoesByManifestoAsync(manifestoId);
        }
    }
}