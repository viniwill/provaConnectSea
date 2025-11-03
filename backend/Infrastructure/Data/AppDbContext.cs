using Microsoft.EntityFrameworkCore;
using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Manifesto> Manifestos { get; set; }
        public DbSet<Escala> Escalas { get; set; }
        public DbSet<ManifestoEscala> ManifestoEscalas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configurar chave composta para ManifestoEscala
            modelBuilder.Entity<ManifestoEscala>()
                .HasKey(me => new { me.ManifestoId, me.EscalaId });
                
            // Configurar relacionamentos
            modelBuilder.Entity<ManifestoEscala>()
                .HasOne(me => me.Manifesto)
                .WithMany()
                .HasForeignKey(me => me.ManifestoId);
                
            modelBuilder.Entity<ManifestoEscala>()
                .HasOne(me => me.Escala)
                .WithMany()
                .HasForeignKey(me => me.EscalaId);
        }
    }
}