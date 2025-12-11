using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AulaAPI.Models
{
    [Table("plano")]
    public class Plano

    {
        [Key] 
        public int Id_Plano { get; set; }

        public string Descricao { get; set; }

        public double ValorSugerido { get; set; }

        public bool Atv {  get; set; }
    }
}
