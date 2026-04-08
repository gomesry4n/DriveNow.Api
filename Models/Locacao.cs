namespace DriveNow.Api.Models
{
    public class Locacao
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public int VeiculoId { get; set; }
        public Veiculo Veiculo { get; set; }

        public DateTime DataRetirada { get; set; }
        public DateTime DataDevolucao { get; set; }

        public decimal ValorTotal { get; set; }
    }
}