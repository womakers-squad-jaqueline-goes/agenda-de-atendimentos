using Agenda.Api.Data;
using Agenda.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Features.Servicos;

public class ServicoRepository : IServicoRepository
{
    private readonly AgendaDbContext _contexto;

    public ServicoRepository(AgendaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Servico>> ListarAsync(int profissionalId)
    {
        return await _contexto.Servicos
            .AsNoTracking()
            .Where(servico => servico.ProfissionalId == profissionalId)
            .OrderBy(servico => servico.Nome)
            .ToListAsync();
    }

    public async Task<Servico?> BuscarPorIdAsync(int id, int profissionalId)
    {
        return await _contexto.Servicos
            .FirstOrDefaultAsync(servico =>
                servico.Id == id && servico.ProfissionalId == profissionalId);
    }

    public async Task<bool> PossuiAgendamentosAsync(int id)
    {
        return await _contexto.Agendamentos
            .AnyAsync(agendamento => agendamento.ServicoId == id);
    }

    public async Task AdicionarAsync(Servico servico)
    {
        await _contexto.Servicos.AddAsync(servico);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Servico servico)
    {
        _contexto.Servicos.Update(servico);
        await _contexto.SaveChangesAsync();
    }

    public async Task<bool> TentarRemoverAsync(Servico servico)
    {
        try
        {
            _contexto.Servicos.Remove(servico);
            await _contexto.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException exception) when (exception.EhViolacaoDeChaveEstrangeira())
        {
            return false;
        }
    }
}
