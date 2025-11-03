using Microsoft.AspNetCore.Mvc;
using ProvaConnectSea.Api.Application.Interfaces;
using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EscalasController : ControllerBase
    {
        private readonly IEscalaService _service;
        
        public EscalasController(IEscalaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Escala>>> Get()
        {
            try
            {
                var escalas = await _service.GetAllEscalasAsync();
                return Ok(escalas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }

        [HttpGet("by-navio/{navio}")]
        public async Task<ActionResult<IEnumerable<Escala>>> GetByNavio(string navio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(navio))
                    return BadRequest(new { message = "Nome do navio é obrigatório" });

                var escalas = await _service.GetEscalasByNavioAsync(navio);
                return Ok(escalas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Escala>> Get(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "ID deve ser maior que zero" });

                var escala = await _service.GetEscalaByIdAsync(id);
                if (escala == null)
                    return NotFound(new { message = $"Escala com ID {id} não encontrada" });

                return Ok(escala);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }
    }
}