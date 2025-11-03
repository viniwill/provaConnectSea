using Microsoft.EntityFrameworkCore;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Domain.Interfaces;
using ProvaConnectSea.Api.Infrastructure.Data;

namespace ProvaConnectSea.Api.Infrastructure.Repositories
{
    public class EscalaRepository : IEscalaRepository
    {
        private readonly AppDbContext _context;

        public EscalaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Escala>> GetAllAsync()
        {
            return await _context.Escalas.OrderBy(e => e.Id).ToListAsync();
        }

        public async Task<Escala?> GetByIdAsync(int id)
        {
            return await _context.Escalas.FindAsync(id);
        }

        public async Task<IEnumerable<Escala>> GetByNavioAsync(string navio)
        {
            return await _context.Escalas
                .Where(e => e.Navio.ToLower().Contains(navio.ToLower()))
                .OrderBy(e => e.Id)
                .ToListAsync();
        }
    }
}