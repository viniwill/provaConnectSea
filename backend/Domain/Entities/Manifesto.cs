using System.ComponentModel.DataAnnotations;

namespace ProvaConnectSea.Api.Domain.Entities
{
    public class Manifesto
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Número é obrigatório")]
        [StringLength(50, ErrorMessage = "Número deve ter no máximo 50 caracteres")]
        public string Numero { get; set; } = null!;
        
        [Required(ErrorMessage = "Tipo é obrigatório")]
        [StringLength(30, ErrorMessage = "Tipo deve ter no máximo 30 caracteres")]
        public string Tipo { get; set; } = null!;
        
        [Required(ErrorMessage = "Navio é obrigatório")]
        [StringLength(100, ErrorMessage = "Navio deve ter no máximo 100 caracteres")]
        public string Navio { get; set; } = null!;
        
        [Required(ErrorMessage = "Porto de origem é obrigatório")]
        [StringLength(100, ErrorMessage = "Porto de origem deve ter no máximo 100 caracteres")]
        public string PortoOrigem { get; set; } = null!;
        
        [Required(ErrorMessage = "Porto de destino é obrigatório")]
        [StringLength(100, ErrorMessage = "Porto de destino deve ter no máximo 100 caracteres")]
        public string PortoDestino { get; set; } = null!;
    }
}