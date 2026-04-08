namespace DriveNow.Api.Controllers;

using DriveNow.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    // GET
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> BuscarClientes()
    {
        return Ok(await _context.Clientes.ToListAsync());
    }

    // GET por ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> BuscarPorId(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
            return NotFound("Cliente não encontrado.");

        return Ok(cliente);
    }

    // POST
    [HttpPost]
    public async Task<ActionResult> CriarCliente(Cliente cliente)
    {
        // valida CPF simples
        if (cliente.Cpf.Length != 11)
            return BadRequest("CPF deve ter 11 dígitos.");

        // valida duplicidade
        var existe = await _context.Clientes
            .AnyAsync(c => c.Email == cliente.Email || c.Cpf == cliente.Cpf);

        if (existe)
            return Conflict("Email ou CPF já cadastrado.");

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(BuscarPorId), new { id = cliente.Id }, cliente);
    }

    // PUT
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarCliente(int id, Cliente cliente)
    {
        if (id != cliente.Id)
            return BadRequest("ID inválido.");

        var existe = await _context.Clientes.AnyAsync(c => c.Id == id);

        if (!existe)
            return NotFound("Cliente não encontrado.");

        var duplicado = await _context.Clientes
            .AnyAsync(c => (c.Email == cliente.Email || c.Cpf == cliente.Cpf) && c.Id != id);

        if (duplicado)
            return Conflict("Email ou CPF já cadastrado.");

        _context.Entry(cliente).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarCliente(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
            return NotFound("Cliente não encontrado.");

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}