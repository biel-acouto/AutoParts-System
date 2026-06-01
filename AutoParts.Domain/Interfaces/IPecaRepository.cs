using AutoParts.Domain.Entities;

namespace AutoParts.Domain.Interfaces;

public interface IPecaRepository
{
    Task<IEnumerable<Peca>> GetAllAsync();
    Task<Peca?> GetByIdAsync(int id);
    Task AddAsync(Peca peca);
    Task UpdateAsync(Peca peca);
    Task DeleteAsync(int id);
}