using AutoParts.Domain.Entities;
using AutoParts.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly AppDbContext _context;
    public CategoriaController(AppDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> Post(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return Ok(categoria);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Categoria>>> Get() 
        => await _context.Categorias.ToListAsync();
}