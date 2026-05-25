using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica_Final.Models
{
    public class Preguntas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Enunciado { get; set; }

        public string Categoria { get; set; }

        public string Estado { get; set; } = "Sin resolver";


    }
}
