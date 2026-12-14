using Agenda.Api.Data;
using Agenda.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Features.Clientes;

public class ClienteRepository : IClienteRepository
{
    private readonly AgendaDbContext _contexto;

    public ClienteRepository(AgendaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Cliente>> ListarAsync(int profissionalId)
    {
        return await _contexto.Clientes
            .AsNoTracking()
            .Where(cliente => cliente.ProfissionalId == profissionalId)
            .OrderBy(cliente => cliente.Nome)
            .ToListAsync();
    }

    public async Task<Cliente?> BuscarPorIdAsync(int id, int profissionalId)
    {
        return await _contexto.Clientes
            .FirstOrDefaultAsync(cliente =>
                cliente.Id == id && cliente.ProfissionalId == profissionalId);
    }

    public async Task<bool> PossuiAgendamentosAsync(int id)
    {
        return await _contexto.Agendamentos
            .AnyAsync(agendamento => agendamento.ClienteId == id);
    }

    public async Task AdicionarAsync(Cliente cliente)
    {
        await _contexto.Clientes.AddAsync(cliente);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        _contexto.Clientes.Update(cliente);
        await _contexto.SaveChangesAsync();
    }

    public async Task<bool> TentarRemoverAsync(Cliente cliente)
    {
        try
        {
            _contexto.Clientes.Remove(cliente);
            await _contexto.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException exception) when (exception.EhViolacaoDeChaveEstrangeira())
        {
            return false;
        }
    }
}
