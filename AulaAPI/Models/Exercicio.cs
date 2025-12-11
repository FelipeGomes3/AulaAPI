using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AulaAPI.Models
{
    [Table("exercicio")]
    public class Exercicio
    
    {
        [Key]
        public int Id_exercicio { get; set; }

        public string Nome { get; set; }

        public string Descricao { get; set; }

        public string MusculoAlvo { get; set; }
    }
}
