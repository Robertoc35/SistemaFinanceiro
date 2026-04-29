using System.ComponentModel.DataAnnotations;

namespace SistemaFinanceiro.Models
{
    public class Lancamento
    {
        public int ID { get; set; }
        [Required]
        public string Descricao { get; set; } 
        [Required]
        public decimal Valor { get; set; }
        [Required]
        public string Tipo { get; set; }
        [Required]
        public string Categoria { get; set; }
        [Required]
        public DateTime Data { get; set; }

    }

}
