using Agenda.Api.Data;
using Agenda.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Features.Expedientes;

public class ExpedienteRepository : IExpedienteRepository
{
    private readonly AgendaDbContext _contexto;

    public ExpedienteRepository(AgendaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Expediente>> ListarAsync(int profissionalId)
    {
        return await _contexto.Expedientes
            .AsNoTracking()
            .Where(expediente => expediente.ProfissionalId == profissionalId)
            .OrderBy(expediente => expediente.DiaDaSemana)
            .ToListAsync();
    }

    public async Task<Expediente?> BuscarPorDiaAsync(int profissionalId, DayOfWeek dia)
    {
        return await _contexto.Expedientes
            .FirstOrDefaultAsync(expediente =>
                expediente.ProfissionalId == profissionalId
                && expediente.DiaDaSemana == dia);
    }

    public async Task<bool> TentarAdicionarAsync(Expediente expediente)
    {
        try
        {
            await _contexto.Expedientes.AddAsync(expediente);
            await _contexto.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException exception) when (exception.EhViolacaoDeUnicidade())
        {
            return false;
        }
    }

    public async Task AtualizarAsync(Expediente expediente)
    {
        _contexto.Expedientes.Update(expediente);
        await _contexto.SaveChangesAsync();
    }

    public async Task RemoverAsync(Expediente expediente)
    {
        _contexto.Expedientes.Remove(expediente);
        await _contexto.SaveChangesAsync();
    }
}
