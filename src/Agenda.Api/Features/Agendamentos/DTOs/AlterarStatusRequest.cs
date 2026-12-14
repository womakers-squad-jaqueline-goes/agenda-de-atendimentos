using System.ComponentModel.DataAnnotations;
using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public class AlterarStatusRequest
{
    /// <summary>Valores aceitos: Agendado, Concluido, Cancelado e Faltou.</summary>
    [Required(ErrorMessage = "O status é obrigatório.")]
    public StatusAgendamento? Status { get; set; }
}
