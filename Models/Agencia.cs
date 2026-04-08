namespace DriveNow.Api.Models;

using System.ComponentModel.DataAnnotations;

public class Agencia
{
    public int Id { get; set; }

    [Required]
    public string NomeFantasia { get; set; }

    [Required]
    [StringLength(8)]
    public string Cep { get; set; }

    public string Logradouro { get; set; }
    public string Bairro { get; set; }
    public string Localidade { get; set; }
    public string Uf { get; set; }
}