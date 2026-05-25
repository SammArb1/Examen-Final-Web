using Practica_Final.DAO;
using Practica_Final.Interface;
using Practica_Final.Models;

namespace Practica_Final.Services
{
    public class RespuestaService : IRespuestaService
    {
        private readonly ApplicationDbContext _context;

        public RespuestaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Respuestas> Create(Respuestas nuevaRespuesta)
        {
            _context.Respuestas.Add(nuevaRespuesta);

            await CambiarEstadoPreguntaAResuelta(nuevaRespuesta.PreguntaId);

            await _context.SaveChangesAsync();

            return nuevaRespuesta;
        }

        private async Task CambiarEstadoPreguntaAResuelta(int preguntaId)
        {
            var pregunta = await _context.Preguntas.FindAsync(preguntaId);

            if (pregunta != null)
            {
                pregunta.Estado = "Resuelta";
            }
        }
    }
}