using System.ComponentModel.DataAnnotations;

namespace AutoParts.Domain.Entities;

public class Peca
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da peça é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da peça não pode passar de 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição da peça é obrigatória.")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "A marca da peça é obrigatória.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo do carro compatível é obrigatório.")]
    public string ModeloCarro { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ano compatível é obrigatório.")]
    [Range(1900, 2100, ErrorMessage = "Por favor, insira um ano válido entre 1900 e 2100.")]
    public int AnoCompativel { get; set; }

    [Required(ErrorMessage = "O preço da peça é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior do que zero.")]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "A quantidade em estoque é obrigatória.")]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa.")]
    public int QuantidadeEstoque { get; set; }

    [Required(ErrorMessage = "O ID da categoria é obrigatório.")]
    public int CategoriaId { get; set; }

    public string ImagemUrl { get; set; } = string.Empty;

    // Propriedade de Navegação do Entity Framework
    public Categoria? Categoria { get; set; }
}