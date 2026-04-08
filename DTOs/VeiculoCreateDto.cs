namespace DriveNow.Api.DTOs
{
    public class VeiculoCreateDto
    {
        public string Modelo { get; set; }
        public string Placa { get; set; }
        public decimal ValorDiaria { get; set; }
        public int AgenciaId { get; set; }
    }
}