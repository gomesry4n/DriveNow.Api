namespace DriveNow.Api.Controllers;

using DriveNow.Api.DTOs;
using DriveNow.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class LocacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public LocacoesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocacaoResponseDto>>> Get()
    {
        var locacoes = await _context.Locacoes
            .Include(l => l.Cliente)
            .Include(l => l.Veiculo)
            .ToListAsync();

        var response = locacoes.Select(l => new LocacaoResponseDto
        {
            Id = l.Id,
            Cliente = l.Cliente.Nome,
            Veiculo = l.Veiculo.Modelo,
            DataRetirada = l.DataRetirada,
            DataDevolucao = l.DataDevolucao,
            ValorTotal = l.ValorTotal
        });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LocacaoResponseDto>> GetById(int id)
    {
        var locacao = await _context.Locacoes
            .Include(l => l.Cliente)
            .Include(l => l.Veiculo)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (locacao == null)
            return NotFound("Locação não encontrada.");

        var response = new LocacaoResponseDto
        {
            Id = locacao.Id,
            Cliente = locacao.Cliente.Nome,
            Veiculo = locacao.Veiculo.Modelo,
            DataRetirada = locacao.DataRetirada,
            DataDevolucao = locacao.DataDevolucao,
            ValorTotal = locacao.ValorTotal
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(LocacaoCreateDto dto)
    {
        var clienteExiste = await _context.Clientes
            .AnyAsync(c => c.Id == dto.ClienteId);

        if (!clienteExiste)
            return BadRequest("Cliente não existe.");

        var veiculo = await _context.Veiculos
            .FirstOrDefaultAsync(v => v.Id == dto.VeiculoId);

        if (veiculo == null)
            return BadRequest("Veículo não existe.");

        var ocupado = await _context.Locacoes.AnyAsync(l =>
            l.VeiculoId == dto.VeiculoId &&
            dto.DataRetirada < l.DataDevolucao &&
            dto.DataDevolucao > l.DataRetirada
        );

        if (ocupado)
            return BadRequest("Veículo já está alugado nesse período.");

        var dias = (dto.DataDevolucao - dto.DataRetirada).Days;

        if (dias <= 0)
            return BadRequest("Datas inválidas.");

        var valorTotal = dias * veiculo.ValorDiaria;

        var locacao = new Locacao
        {
            ClienteId = dto.ClienteId,
            VeiculoId = dto.VeiculoId,
            DataRetirada = dto.DataRetirada,
            DataDevolucao = dto.DataDevolucao,
            ValorTotal = valorTotal
        };

        _context.Locacoes.Add(locacao);
        await _context.SaveChangesAsync();

        return Ok(locacao);
    }
}