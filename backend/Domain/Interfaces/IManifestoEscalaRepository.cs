using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Domain.Interfaces
{
    public interface IManifestoEscalaRepository
    {
        Task<bool> VincularAsync(int manifestoId, List<int> escalaIds, string usuario = "Sistema");
        Task<List<ManifestoEscala>> GetVinculacoesByManifestoAsync(int manifestoId);
        Task<bool> ExisteVinculacaoAsync(int manifestoId, int escalaId);
    }
}