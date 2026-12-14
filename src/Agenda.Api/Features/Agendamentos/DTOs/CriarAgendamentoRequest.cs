using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.Features.Agendamentos;

public class CriarAgendamentoRequest
{
    [Required(ErrorMessage = "A cliente é obrigatória.")]
    public int? ClienteId { get; set; }

    [Required(ErrorMessage = "O serviço é obrigatório.")]
    public int? ServicoId { get; set; }

    [Required(ErrorMessage = "O horário de início é obrigatório.")]
    public DateTime? Inicio { get; set; }
}
