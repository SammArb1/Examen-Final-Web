using Practica_Final.Models;

namespace Practica_Final.Interface
{
    public interface IRespuestaService
    {
        Task<Respuestas> Create(Respuestas nuevaRespuesta);
    }
}