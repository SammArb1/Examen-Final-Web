using Microsoft.AspNetCore.Mvc;
using Practica_Final.Interface;
using Practica_Final.Models;

namespace Practica_Final.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreguntasController : ControllerBase
    {
        private readonly IPreguntaService _preguntaService;

        public PreguntasController(IPreguntaService preguntaService)
        {
            _preguntaService = preguntaService;
        }

     
        [HttpPost]
        public async Task<IActionResult> PostPregunta([FromBody] Preguntas nuevaPregunta)
        {
            var resultado = await _preguntaService.Create(nuevaPregunta);
            return Ok(resultado); 
        }

        
        [HttpGet("{estado}")] 
        public async Task<IActionResult> GetPreguntasByEstado(string estado)
        {
            var resultado = await _preguntaService.GetByEstado(estado);
            return Ok(resultado);
        }
    }
}