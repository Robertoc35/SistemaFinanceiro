namespace SistemaFinanceiro.Models
{
    public class FiltroFinanceiro
    {
        public DateTime? DataInicial { get; set; }
        public DateTime? DataFinal { get; set; }
        public List<Lancamento> Lancamentos { get; set; }

        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal TotalAplicacao { get; set; }
        public decimal Saldo { get; set; }

    }
}
