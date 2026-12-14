using System.ComponentModel.DataAnnotations;
using Agenda.Api.Features.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Features.Agendamentos;

[ApiController]
[Route("api/agendamentos")]
public class AgendamentosController : ControllerBase
{
    private readonly IAgendamentoService _agendamentoService;
    private readonly IMensagemWhatsAppService _mensagemWhatsAppService;
    private readonly ProfissionalAutenticadaService _profissionalAutenticadaService;

    public AgendamentosController(
        IAgendamentoService agendamentoService,
        IMensagemWhatsAppService mensagemWhatsAppService,
        ProfissionalAutenticadaService profissionalAutenticadaService)
    {
        _agendamentoService = agendamentoService;
        _mensagemWhatsAppService = mensagemWhatsAppService;
        _profissionalAutenticadaService = profissionalAutenticadaService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AgendamentoResponse>> Criar(
        [FromBody] CriarAgendamentoRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();
        var resposta = await _agendamentoService.CriarAsync(profissionalId, request);

        return StatusCode(StatusCodes.Status201Created, resposta);
    }

    /// <param name="data">Data ISO obrigatória. Exemplo: 2026-11-03.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AgendamentoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<AgendamentoResponse>>> ListarPorData(
        [FromQuery, Required(ErrorMessage = "A data é obrigatória.")] DateOnly? data)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _agendamentoService.ListarPorDataAsync(profissionalId, data!.Value));
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AgendamentoResponse>> AlterarStatus(
        int id,
        [FromBody] AlterarStatusRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _agendamentoService.AlterarStatusAsync(profissionalId, id, request));
    }

    /// <remarks>Retorna a mensagem conforme o status e o link wa.me para abrir a conversa.</remarks>
    [HttpGet("{id:int}/whatsapp")]
    [ProducesResponseType(typeof(MensagemWhatsAppResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MensagemWhatsAppResponse>> ObterMensagemWhatsApp(int id)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _mensagemWhatsAppService.ObterAsync(profissionalId, id));
    }
}
