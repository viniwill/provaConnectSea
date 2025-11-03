using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Application.Interfaces
{
    public interface IEscalaService
    {
        Task<IEnumerable<Escala>> GetAllEscalasAsync();
        Task<Escala?> GetEscalaByIdAsync(int id);
        Task<IEnumerable<Escala>> GetEscalasByNavioAsync(string navio);
    }
}