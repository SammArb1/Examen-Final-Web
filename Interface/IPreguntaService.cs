using Practica_Final.Models;

namespace Practica_Final.Interface
{
    public interface IPreguntaService
    {
      
        Task<Preguntas> Create(Preguntas nuevaPregunta);

        Task<List<Preguntas>> GetByEstado(string estado);
    }
}