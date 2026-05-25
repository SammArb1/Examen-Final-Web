using Microsoft.AspNetCore.Mvc;
using Practica_Final.Interface;
using Practica_Final.Models;

namespace Practica_Final.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class RespuestasController : ControllerBase
    {
        private readonly IRespuestaService _respuestaService;

        public RespuestasController(IRespuestaService respuestaService)
        {
            _respuestaService = respuestaService;
        }

        [HttpPost]
        public async Task<IActionResult> PostRespuesta([FromBody] Respuestas nuevaRespuesta)
        {
            var resultado = await _respuestaService.Create(nuevaRespuesta);
            return Ok(resultado);
        }
    }
}