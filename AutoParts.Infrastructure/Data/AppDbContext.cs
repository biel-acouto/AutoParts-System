using AutoParts.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Aqui dizemos ao EF que essas classes devem virar tabelas
    public DbSet<Peca> Pecas { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Aqui podemos configurar regras específicas, como chaves ou nomes de tabelas
        modelBuilder.Entity<Peca>().Property(p => p.Preco).HasPrecision(18, 2);
    }
}