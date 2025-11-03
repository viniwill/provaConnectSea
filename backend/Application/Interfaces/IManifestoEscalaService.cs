using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Application.Interfaces
{
    public interface IManifestoEscalaService
    {
        Task<bool> VincularManifestoEscalasAsync(int manifestoId, List<int> escalaIds, string usuario = "Sistema");
        Task<List<ManifestoEscala>> GetVinculacoesByManifestoAsync(int manifestoId);
    }
}