using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Domain.Interfaces
{
    public interface IManifestoRepository
    {
        Task<IEnumerable<Manifesto>> GetAllAsync();
        Task<Manifesto?> GetByIdAsync(int id);
    }
}