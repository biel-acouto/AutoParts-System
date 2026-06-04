using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using AutoParts.Domain.Entities;
using AutoParts.Infrastructure.Data;

namespace AutoParts.API.Controllers;

[Authorize] // Protege tudo por padrão
[ApiController]
[Route("api/[controller]")]
public class PecaController : ControllerBase
{
    private readonly AppDbContext _context;

    // CONSTRUTOR: Resolve o erro do "_context" não existir
    public PecaController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Peca (A Vitrine)
    [AllowAnonymous] // Abre exceção para a loja virtual funcionar sem login!
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Peca>>> Get()
    {
        return await _context.Pecas
            .Include(p => p.Categoria)
            .ToListAsync();
    }

    // GET: api/Peca/5 (Busca uma peça específica)
    // Resolve o erro do "GetPeca" não existir
    [HttpGet("{id}")]
    public async Task<ActionResult<Peca>> GetPeca(int id)
    {
        var peca = await _context.Pecas
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (peca == null) return NotFound();
        return peca;
    }

    // POST: api/Peca (Cadastro de nova peça)
    [HttpPost]
    public async Task<ActionResult<Peca>> Post(Peca peca)
    {
        if (!ModelState.IsValid)
        {
        return BadRequest(ModelState);
        }

        _context.Pecas.Add(peca);
        await _context.SaveChangesAsync();
        
     
        return CreatedAtAction(nameof(Get), new { id = peca.Id }, peca);
    }

    // PUT: api/Peca/5 (Editar uma peça)
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Peca pecaAtualizada)
    {
        if (id != pecaAtualizada.Id)
        {
            return BadRequest("O ID da URL não bate com o ID da peça.");
        }

        _context.Entry(pecaAtualizada).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent(); // Retorna 204 (Sucesso, sem conteúdo na tela)
    }

    // DELETE: api/Peca/5 (Excluir uma peça)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var peca = await _context.Pecas.FindAsync(id);
        if (peca == null)
        {
            return NotFound("Peça não encontrada.");
        }

        _context.Pecas.Remove(peca);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Peca/comprar
    [AllowAnonymous] // Qualquer pessoa pode comprar, não precisa de token
    [HttpPost("comprar")]
    public async Task<IActionResult> FinalizarCompra([FromBody] List<int> pecaIds)
    {
        if (pecaIds == null || !pecaIds.Any())
            return BadRequest("O carrinho está vazio.");

        // Para cada ID no carrinho, vamos buscar no banco e diminuir o estoque
        foreach (var id in pecaIds)
        {
            var peca = await _context.Pecas.FindAsync(id);
                
            if (peca == null)
                return NotFound($"Peça com ID {id} não encontrada.");

            if (peca.QuantidadeEstoque <= 0)
                return BadRequest($"A peça '{peca.Nome}' esgotou nosso estoque!");

            // Baixa no estoque
            peca.QuantidadeEstoque -= 1;
        }

        // Salva todas as alterações no banco de dados de uma vez só
        await _context.SaveChangesAsync();

        return Ok(new { mensagem = "Compra realizada com sucesso!" });
    }
}