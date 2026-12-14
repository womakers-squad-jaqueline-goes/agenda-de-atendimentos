using Agenda.Api.Features.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Features.Servicos;

[ApiController]
[Route("api/servicos")]
public class ServicosController : ControllerBase
{
    private readonly IServicoService _servicoService;
    private readonly ProfissionalAutenticadaService _profissionalAutenticadaService;

    public ServicosController(
        IServicoService servicoService,
        ProfissionalAutenticadaService profissionalAutenticadaService)
    {
        _servicoService = servicoService;
        _profissionalAutenticadaService = profissionalAutenticadaService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServicoResponse>> Criar([FromBody] ServicoRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();
        var resposta = await _servicoService.CriarAsync(profissionalId, request);

        return StatusCode(StatusCodes.Status201Created, resposta);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServicoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServicoResponse>>> Listar()
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _servicoService.ListarAsync(profissionalId));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServicoResponse>> Atualizar(
        int id,
        [FromBody] ServicoRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _servicoService.AtualizarAsync(profissionalId, id, request));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        await _servicoService.RemoverAsync(profissionalId, id);

        return NoContent();
    }
}
