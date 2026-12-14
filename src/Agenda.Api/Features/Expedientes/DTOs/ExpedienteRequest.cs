using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.Features.Expedientes;

public class ExpedienteRequest
{
    [Required(ErrorMessage = "O horário de início é obrigatório.")]
    public TimeOnly? Inicio { get; set; }

    [Required(ErrorMessage = "O horário de fim é obrigatório.")]
    public TimeOnly? Fim { get; set; }
}
