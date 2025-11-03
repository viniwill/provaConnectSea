using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Domain.Interfaces
{
    public interface IEscalaRepository
    {
        Task<IEnumerable<Escala>> GetAllAsync();
        Task<Escala?> GetByIdAsync(int id);
        Task<IEnumerable<Escala>> GetByNavioAsync(string navio);
    }
}