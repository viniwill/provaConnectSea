using System.ComponentModel.DataAnnotations;

namespace ProvaConnectSea.Api.Domain.Entities
{
    public class ManifestoEscala
    {
        [Key]
        public int ManifestoId { get; set; }
        
        [Key]
        public int EscalaId { get; set; }
        
        public DateTime DataVinculacao { get; set; } = DateTime.Now;
        
        [StringLength(100)]
        public string Usuario { get; set; } = "Sistema";
        
        // Navigation properties
        public Manifesto Manifesto { get; set; } = null!;
        public Escala Escala { get; set; } = null!;
    }
}