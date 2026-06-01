namespace AutoParts.Domain.Entities;

public class Peca
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string ModeloCarro { get; set; } = string.Empty; // Ex: Civic, Onix, Gol
    public int AnoCompativel { get; set; }
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    
    // Relacionamento: Uma peça pertence a uma categoria
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; } = null!;
}