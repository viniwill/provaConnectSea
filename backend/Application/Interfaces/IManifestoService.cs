using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Application.Interfaces
{
    public interface IManifestoService
    {
        Task<IEnumerable<Manifesto>> GetAllManifestosAsync();
        Task<Manifesto?> GetManifestoByIdAsync(int id);
    }
}