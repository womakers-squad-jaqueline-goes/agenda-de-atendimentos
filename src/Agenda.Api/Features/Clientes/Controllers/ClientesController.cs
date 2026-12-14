using Agenda.Api.Features.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Features.Clientes;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly ProfissionalAutenticadaService _profissionalAutenticadaService;

    public ClientesController(
        IClienteService clienteService,
        ProfissionalAutenticadaService profissionalAutenticadaService)
    {
        _clienteService = clienteService;
        _profissionalAutenticadaService = profissionalAutenticadaService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteResponse>> Criar([FromBody] ClienteRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();
        var resposta = await _clienteService.CriarAsync(profissionalId, request);

        return StatusCode(StatusCodes.Status201Created, resposta);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClienteResponse>>> Listar()
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _clienteService.ListarAsync(profissionalId));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponse>> Atualizar(
        int id,
        [FromBody] ClienteRequest request)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        return Ok(await _clienteService.AtualizarAsync(profissionalId, id, request));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        var profissionalId = _profissionalAutenticadaService.ObterId();

        await _clienteService.RemoverAsync(profissionalId, id);

        return NoContent();
    }
}
