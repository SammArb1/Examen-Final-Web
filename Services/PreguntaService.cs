using Microsoft.EntityFrameworkCore;
using Practica_Final.DAO;
using Practica_Final.Interface;
using Practica_Final.Models;

namespace Practica_Final.Services
{
    public class PreguntaService : IPreguntaService
    {
        private readonly ApplicationDbContext _context;

        public PreguntaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Preguntas> Create(Preguntas nuevaPregunta)
        {
            _context.Preguntas.Add(nuevaPregunta);
            await _context.SaveChangesAsync();
            return nuevaPregunta;
        }

        public async Task<List<Preguntas>> GetByEstado(string estado)
        {
            return await _context.Preguntas
                .Where(p => p.Estado == estado)
                .ToListAsync();
        }
    }
}