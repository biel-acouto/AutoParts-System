namespace AutoParts.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    // Relacionamento: Uma categoria pode ter várias peças
    public ICollection<Peca> Pecas { get; set; } = new List<Peca>();
}