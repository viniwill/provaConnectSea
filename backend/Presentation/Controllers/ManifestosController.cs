using Microsoft.AspNetCore.Mvc;
using ProvaConnectSea.Api.Application.Interfaces;
using ProvaConnectSea.Api.Domain.Entities;

namespace ProvaConnectSea.Api.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManifestosController : ControllerBase
    {
        private readonly IManifestoService _service;
        
        public ManifestosController(IManifestoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manifesto>>> Get()
        {
            try
            {
                var manifestos = await _service.GetAllManifestosAsync();
                return Ok(manifestos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Manifesto>> Get(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "ID deve ser maior que zero" });

                var manifesto = await _service.GetManifestoByIdAsync(id);
                if (manifesto == null)
                    return NotFound(new { message = $"Manifesto com ID {id} não encontrado" });

                return Ok(manifesto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
            }
        }
    }
}