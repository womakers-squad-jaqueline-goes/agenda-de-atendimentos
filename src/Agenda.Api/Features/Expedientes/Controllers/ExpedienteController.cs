using Agenda.Api.Features.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Features.Expedientes;

[ApiController]
[Route("api/expediente")]
public class ExpedienteController : ControllerBase
{
    private readonly IExpedienteService _expedienteService;
    private readonly ProfissionalAutenticadaService _profissionalAutenticadaService;

    public ExpedienteController(
        IExpedienteService expedienteService,
        ProfissionalAutenticadaService profissionalAutenticadaService)
    {
        _expedienteService = expedienteService;
        _profissionalAutenticadaService = profissionalAutenticadaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExpedienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExpedienteResponse>>> Listar()
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _expedienteService.ListarAsync(profissionalId));
    }

    /// <remarks>Dia na URL: 0 = domingo, 1 = segunda-feira ... 6 = sábado.</remarks>
    [HttpPut("{dia:int}")]
    [ProducesResponseType(typeof(ExpedienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExpedienteResponse>> Definir(
        int dia,
        [FromBody] ExpedienteRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _expedienteService.DefinirAsync(profissionalId, dia, request));
    }

    [HttpDelete("{dia:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int dia)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        await _expedienteService.RemoverAsync(profissionalId, dia);

        return NoContent();
    }
}
