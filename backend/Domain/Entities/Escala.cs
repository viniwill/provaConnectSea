using System.ComponentModel.DataAnnotations;

namespace ProvaConnectSea.Api.Domain.Entities
{
    public class Escala
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Navio é obrigatório")]
        [StringLength(100, ErrorMessage = "Navio deve ter no máximo 100 caracteres")]
        public string Navio { get; set; } = null!;
        
        [Required(ErrorMessage = "Porto é obrigatório")]
        [StringLength(100, ErrorMessage = "Porto deve ter no máximo 100 caracteres")]
        public string Porto { get; set; } = null!;
        
        [Required(ErrorMessage = "Status é obrigatório")]
        [StringLength(50, ErrorMessage = "Status deve ter no máximo 50 caracteres")]
        public string Status { get; set; } = null!;
        
        public DateTime? Eta { get; set; }
        public DateTime? Etb { get; set; }
        public DateTime? Etd { get; set; }
    }
}