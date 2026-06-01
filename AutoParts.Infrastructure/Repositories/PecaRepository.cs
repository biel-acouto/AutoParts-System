using AutoParts.Domain.Entities;
using AutoParts.Domain.Interfaces;
using AutoParts.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Infrastructure.Repositories;

public class PecaRepository : IPecaRepository
{
    private readonly AppDbContext _context;

    public PecaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Peca>> GetAllAsync() => await _context.Pecas.ToListAsync();

    public async Task<Peca?> GetByIdAsync(int id) => await _context.Pecas.FindAsync(id);

    public async Task AddAsync(Peca peca)
    {
        await _context.Pecas.AddAsync(peca);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Peca peca)
    {
        _context.Pecas.Update(peca);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var peca = await GetByIdAsync(id);
        if (peca != null)
        {
            _context.Pecas.Remove(peca);
            await _context.SaveChangesAsync();
        }
    }
}