namespace DriveNow.Api.DTOs
{
    public class VeiculoResponseDto
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        public string Placa { get; set; }
        public decimal ValorDiaria { get; set; }

        public int AgenciaId { get; set; }
        public string NomeAgencia { get; set; }
    }
}