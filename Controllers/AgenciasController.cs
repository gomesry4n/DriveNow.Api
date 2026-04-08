namespace DriveNow.Api.Controllers;

using DriveNow.Api.Models;
using DriveNow.Api.Services;
using DriveNow.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class AgenciasController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ViaCepService _viaCep;

    public AgenciasController(AppDbContext context, ViaCepService viaCep)
    {
        _context = context;
        _viaCep = viaCep;
    }

    // GET
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AgenciaResponseDto>>> Buscar()
    {
        var agencias = await _context.Agencias.ToListAsync();

        var response = agencias.Select(a => new AgenciaResponseDto
        {
            Id = a.Id,
            NomeFantasia = a.NomeFantasia,
            Cep = a.Cep,
            Logradouro = a.Logradouro,
            Bairro = a.Bairro,
            Localidade = a.Localidade,
            Uf = a.Uf
        });

        return Ok(response);
    }

    // POST
    [HttpPost]
    public async Task<ActionResult> Criar(AgenciaCreateDto dto)
    {
        var endereco = await _viaCep.BuscarEndereco(dto.Cep);

        if (endereco == null || endereco.uf == null)
            return BadRequest("CEP inválido.");

        var agencia = new Agencia
        {
            NomeFantasia = dto.NomeFantasia,
            Cep = dto.Cep,
            Logradouro = endereco.logradouro,
            Bairro = endereco.bairro,
            Localidade = endereco.localidade,
            Uf = endereco.uf
        };

        _context.Agencias.Add(agencia);
        await _context.SaveChangesAsync();

        var response = new AgenciaResponseDto
        {
            Id = agencia.Id,
            NomeFantasia = agencia.NomeFantasia,
            Cep = agencia.Cep,
            Logradouro = agencia.Logradouro,
            Bairro = agencia.Bairro,
            Localidade = agencia.Localidade,
            Uf = agencia.Uf
        };

        return CreatedAtAction(nameof(Buscar), new { id = agencia.Id }, response);
    }
}