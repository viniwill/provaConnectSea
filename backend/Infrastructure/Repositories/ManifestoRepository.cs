using Microsoft.EntityFrameworkCore;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Domain.Interfaces;
using ProvaConnectSea.Api.Infrastructure.Data;

namespace ProvaConnectSea.Api.Infrastructure.Repositories
{
    public class ManifestoRepository : IManifestoRepository
    {
        private readonly AppDbContext _context;

        public ManifestoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Manifesto>> GetAllAsync()
        {
            return await _context.Manifestos.OrderBy(m => m.Id).ToListAsync();
        }

        public async Task<Manifesto?> GetByIdAsync(int id)
        {
            return await _context.Manifestos.FindAsync(id);
        }
    }
}