using System.ComponentModel.DataAnnotations;
using Agenda.Api.Validation;

namespace Agenda.Api.Features.Servicos;

public class ServicoRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A duração é obrigatória.")]
    [Range(5, int.MaxValue, ErrorMessage = "A duração deve ser de pelo menos 5 minutos.")]
    [MultiploDe(5, ErrorMessage = "A duração deve ser múltipla de 5 minutos.")]
    public int? DuracaoMinutos { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.0, double.MaxValue, ErrorMessage = "O preço não pode ser negativo.")]
    public decimal? Preco { get; set; }
}
