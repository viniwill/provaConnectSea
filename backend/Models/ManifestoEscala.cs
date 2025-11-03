using System.ComponentModel.DataAnnotations;

namespace ProvaConnectSea.Api.Models
{
    public class ManifestoEscala
    {
        public int IdManifesto { get; set; }
        public int[] Escalas { get; set; } = Array.Empty<int>();
        public DateTime dtVinculo { get; set; }

    }
}