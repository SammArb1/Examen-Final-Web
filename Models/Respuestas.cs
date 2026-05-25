using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Practica_Final.Models
{
    public class Respuestas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Contenido { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        public int PreguntaId { get; set; }

        [ForeignKey("PreguntaId")]
        public Preguntas? Pregunta {  get; set; }
    }
}
