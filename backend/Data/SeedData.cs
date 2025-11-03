using System.Text.Json;
using ProvaConnectSea.Api.Domain.Entities;
using ProvaConnectSea.Api.Infrastructure.Data;

namespace ProvaConnectSea.Api.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context, string seedFolder)
        {
            if (context.Manifestos.Any() || context.Escalas.Any()) return;

            try
            {
                var manifestosPath = Path.Combine(seedFolder, "manifestos.json");
                var escalasPath = Path.Combine(seedFolder, "escalas.json");

                if (File.Exists(manifestosPath))
                {
                    var json = File.ReadAllText(manifestosPath);
                    var manifestosRaw = JsonSerializer.Deserialize<ManifestoRaw[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (manifestosRaw != null)
                    {
                        var manifestos = manifestosRaw.Select(m => new Manifesto
                        {
                            Id = m.Id,
                            Numero = m.Numero,
                            Tipo = m.Tipo,
                            Navio = m.Navio,
                            PortoOrigem = m.Porto_origem,
                            PortoDestino = m.Porto_destino
                        }).ToList();
                        context.Manifestos.AddRange(manifestos);
                    }
                }

                if (File.Exists(escalasPath))
                {
                    var json = File.ReadAllText(escalasPath);
                    var escalasRaw = JsonSerializer.Deserialize<EscalaRaw[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (escalasRaw != null)
                    {
                        var escalas = escalasRaw.Select(e => new Escala
                        {
                            Id = e.Id,
                            Navio = e.Navio,
                            Porto = e.Porto,
                            Status = e.Status,
                            Eta = ParseMaybeDate(e.Eta),
                            Etb = ParseMaybeDate(e.Etb),
                            Etd = ParseMaybeDate(e.Etd)
                        }).ToList();
                        context.Escalas.AddRange(escalas);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error seeding data: " + ex.Message);
            }
        }

        private static DateTime? ParseMaybeDate(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateTime.TryParse(s, out var dt)) return dt;
            return null;
        }

        private class ManifestoRaw
        {
            public int Id { get; set; }
            public string Numero { get; set; } = null!;
            public string Tipo { get; set; } = null!;
            public string Navio { get; set; } = null!;
            public string Porto_origem { get; set; } = null!;
            public string Porto_destino { get; set; } = null!;
        }

        private class EscalaRaw
        {
            public int Id { get; set; }
            public string Navio { get; set; } = null!;
            public string Porto { get; set; } = null!;
            public string Status { get; set; } = null!;
            public string? Eta { get; set; }
            public string? Etb { get; set; }
            public string? Etd { get; set; }
        }
    }
}
