namespace DriveNow.Api.Controllers;

using DriveNow.Api.Models;
using DriveNow.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class VeiculosController : ControllerBase
{
    private readonly AppDbContext _context;

    public VeiculosController(AppDbContext context)
    {
        _context = context;
    }

    // GET
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VeiculoResponseDto>>> Get()
    {
        var veiculos = await _context.Veiculos
            .Include(v => v.Agencia)
            .ToListAsync();

        var response = veiculos.Select(v => new VeiculoResponseDto
        {
            Id = v.Id,
            Modelo = v.Modelo,
            Placa = v.Placa,
            ValorDiaria = v.ValorDiaria,
            AgenciaId = v.AgenciaId,
            NomeAgencia = v.Agencia.NomeFantasia
        });

        return Ok(response);
    }

    // POST
    [HttpPost]
    public async Task<IActionResult> Post(VeiculoCreateDto dto)
    {
        var agenciaExiste = await _context.Agencias
            .AnyAsync(a => a.Id == dto.AgenciaId);

        if (!agenciaExiste)
            return BadRequest("Agência não existe.");

        var veiculo = new Veiculo
        {
            Modelo = dto.Modelo,
            Placa = dto.Placa,
            ValorDiaria = dto.ValorDiaria,
            AgenciaId = dto.AgenciaId
        };

        _context.Veiculos.Add(veiculo);
        await _context.SaveChangesAsync();

        return Ok(veiculo);
    }
}