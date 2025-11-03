using Microsoft.AspNetCore.Mvc;
using ProvaConnectSea.Api.Application.Interfaces;

namespace ProvaConnectSea.Api.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManifestoEscalasController : ControllerBase
    {
        private readonly IManifestoEscalaService _service;

        public ManifestoEscalasController(IManifestoEscalaService service)
        {
            _service = service;
        }

        [HttpPost("vincular")]
        public async Task<ActionResult> VincularManifestoEscalas([FromBody] VincularRequest request)
        {
            try
            {
                if (request.ManifestoId <= 0 || !request.EscalaIds.Any())
                    return BadRequest(new { message = "ManifestoId e EscalaIds são obrigatórios" });

                var sucesso = await _service.VincularManifestoEscalasAsync(
                    request.ManifestoId, 
                    request.EscalaIds, 
                    request.Usuario ?? "Sistema"
                );

                if (sucesso)
                    return Ok(new { message = "Vinculações realizadas com sucesso" });
                else
                    return BadRequest(new { message = "Erro ao realizar vinculações" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }

        [HttpGet("manifesto/{manifestoId}")]
        public async Task<ActionResult> GetVinculacoesByManifesto(int manifestoId)
        {
            try
            {
                if (manifestoId <= 0)
                    return BadRequest(new { message = "ManifestoId deve ser maior que zero" });

                var vinculacoes = await _service.GetVinculacoesByManifestoAsync(manifestoId);
                return Ok(vinculacoes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }
    }

    public class VincularRequest
    {
        public int ManifestoId { get; set; }
        public List<int> EscalaIds { get; set; } = new();
        public string? Usuario { get; set; }
    }
}