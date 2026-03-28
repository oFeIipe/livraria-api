using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Livraria.Communication.Requests;

public class RequestCreateBook
{
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O título do livro deve conter entre 2 a 120 caracteres")]
    public required string Title { get; set; }
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome do autor do livro deve conter entre 2 a 120 caracteres")]
    public required string Author { get; set; }
    [Required(ErrorMessage = "O gênero do livro é obrigatório")]
    public string Genre { get; set; }
    [DefaultValue(0)]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa")]
    public int Stock { get; set; }
    [DefaultValue(0.0)]
    [Range(0.01, 999999.99, ErrorMessage = "O preço deve ser maior que zero")]
    public decimal Price { get; set; }
}
