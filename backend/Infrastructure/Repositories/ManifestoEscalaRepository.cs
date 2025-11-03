using Microsoft.EntityFrameworkCore;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Domain.Interfaces;
using ProvaConnectSea.Api.Infrastructure.Data;

namespace ProvaConnectSea.Api.Infrastructure.Repositories
{
    public class ManifestoEscalaRepository : IManifestoEscalaRepository
    {
        private readonly AppDbContext _context;

        public ManifestoEscalaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> VincularAsync(int manifestoId, List<int> escalaIds, string usuario = "Sistema")
        {
            try
            {
                var vinculacoes = new List<ManifestoEscala>();
                
                foreach (var escalaId in escalaIds)
                {
                    // Verificar se já existe vinculação
                    var existe = await ExisteVinculacaoAsync(manifestoId, escalaId);
                    if (existe) continue;
                    
                    // Verificar se escala não está cancelada
                    var escala = await _context.Escalas.FindAsync(escalaId);
                    if (escala?.Status == "CANCELADA") continue;
                    
                    vinculacoes.Add(new ManifestoEscala
                    {
                        ManifestoId = manifestoId,
                        EscalaId = escalaId,
                        DataVinculacao = DateTime.Now,
                        Usuario = usuario
                    });
                }
                
                if (vinculacoes.Any())
                {
                    _context.ManifestoEscalas.AddRange(vinculacoes);
                    await _context.SaveChangesAsync();
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<ManifestoEscala>> GetVinculacoesByManifestoAsync(int manifestoId)
        {
            return await _context.ManifestoEscalas
                .Include(me => me.Escala)
                .Where(me => me.ManifestoId == manifestoId)
                .ToListAsync();
        }

        public async Task<bool> ExisteVinculacaoAsync(int manifestoId, int escalaId)
        {
            return await _context.ManifestoEscalas
                .AnyAsync(me => me.ManifestoId == manifestoId && me.EscalaId == escalaId);
        }
    }
}