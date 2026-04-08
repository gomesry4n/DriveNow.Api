namespace DriveNow.Api.DTOs
{
    public class LocacaoResponseDto
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string Veiculo { get; set; }

        public DateTime DataRetirada { get; set; }
        public DateTime DataDevolucao { get; set; }

        public decimal ValorTotal { get; set; }
    }
}