using Practica_Final.Models;
using Microsoft.EntityFrameworkCore;

namespace Practica_Final.DAO
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { 

        }

        public DbSet<Preguntas> Preguntas { get; set; } 
        public DbSet<Respuestas> Respuestas { get; set; }
    }
}
