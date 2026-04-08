namespace DriveNow.Api.DTOs
{
    public class LocacaoCreateDto
    {
        public int ClienteId { get; set; }
        public int VeiculoId { get; set; }
        public DateTime DataRetirada { get; set; }
        public DateTime DataDevolucao { get; set; }
    }
}