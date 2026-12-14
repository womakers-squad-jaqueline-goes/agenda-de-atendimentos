using System.Data;
using Agenda.Api.Data;
using Agenda.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Features.Agendamentos;

public class AgendamentoRepository : IAgendamentoRepository
{
    // O SQLite admite um único escritor por vez. Esta trava serializa a
    // conferência de conflito e a gravação dentro do processo, e a transação
    // Serializable protege o par consulta + gravação no banco.
    private static readonly SemaphoreSlim TravaDeGravacao = new(1, 1);

    private readonly AgendaDbContext _contexto;

    public AgendamentoRepository(AgendaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<bool> TentarAdicionarSemConflitoAsync(Agendamento agendamento)
    {
        await TravaDeGravacao.WaitAsync();

        try
        {
            await using var transacao =
                await _contexto.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var haConflito = await _contexto.Agendamentos
                .AsNoTracking()
                .DaProfissional(agendamento.ProfissionalId)
                .QueOcupamIntervalo(agendamento.Inicio, agendamento.Fim)
                .AnyAsync();

            if (haConflito)
            {
                return false;
            }

            await _contexto.Agendamentos.AddAsync(agendamento);
            await _contexto.SaveChangesAsync();
            await transacao.CommitAsync();

            return true;
        }
        finally
        {
            TravaDeGravacao.Release();
        }
    }

    public async Task<AgendamentoDetalhe?> BuscarDetalhePorIdAsync(int id, int profissionalId)
    {
        var agendamentos = _contexto.Agendamentos
            .AsNoTracking()
            .DaProfissional(profissionalId)
            .Where(agendamento => agendamento.Id == id);

        return await ProjetarDetalhes(agendamentos).FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<AgendamentoDetalhe>> ListarPorPeriodoAsync(
        int profissionalId,
        DateTime inicioInclusivo,
        DateTime fimExclusivo)
    {
        var agendamentos = _contexto.Agendamentos
            .AsNoTracking()
            .DaProfissional(profissionalId)
            .Where(agendamento =>
                agendamento.Inicio >= inicioInclusivo
                && agendamento.Inicio < fimExclusivo);

        return await ProjetarDetalhes(agendamentos).ToListAsync();
    }

    public async Task<bool> TentarAlterarStatusAsync(
        int id,
        int profissionalId,
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus)
    {
        var linhasAfetadas = await _contexto.Agendamentos
            .DaProfissional(profissionalId)
            .Where(agendamento => agendamento.Id == id && agendamento.Status == statusAtual)
            .ExecuteUpdateAsync(alteracao =>
                alteracao.SetProperty(agendamento => agendamento.Status, novoStatus));

        return linhasAfetadas > 0;
    }

    private IQueryable<AgendamentoDetalhe> ProjetarDetalhes(IQueryable<Agendamento> agendamentos) =>
        from agendamento in agendamentos
        join cliente in _contexto.Clientes on agendamento.ClienteId equals cliente.Id
        join servico in _contexto.Servicos on agendamento.ServicoId equals servico.Id
        orderby agendamento.Inicio
        select new AgendamentoDetalhe(
            agendamento.Id,
            cliente.Id,
            cliente.Nome,
            cliente.Telefone,
            servico.Id,
            servico.Nome,
            agendamento.Inicio,
            agendamento.Fim,
            agendamento.PrecoAplicado,
            agendamento.Status);
}
