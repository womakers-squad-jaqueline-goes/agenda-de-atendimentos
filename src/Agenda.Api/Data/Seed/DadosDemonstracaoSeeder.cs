using Agenda.Api.Features.Agendamentos;
using Agenda.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Data.Seed;

public class DadosDemonstracaoSeeder
{
    public const string EmailDemonstracao = "manicure.demo@agenda.test";
    public const string SenhaDemonstracao = "Demo@12345";

    private const string TelefoneLia = "(51) 99999-0000";
    private const string TelefoneBia = "(51) 98888-0000";

    private readonly AgendaDbContext _contexto;
    private readonly IPasswordHasher<Profissional> _passwordHasher;
    private readonly ILogger<DadosDemonstracaoSeeder> _logger;

    public DadosDemonstracaoSeeder(
        AgendaDbContext contexto,
        IPasswordHasher<Profissional> passwordHasher,
        ILogger<DadosDemonstracaoSeeder> logger)
    {
        _contexto = contexto;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        var jaExiste = await _contexto.Profissionais
            .AnyAsync(profissional => profissional.Email == EmailDemonstracao);

        if (jaExiste)
        {
            return;
        }

        await using var transacao = await _contexto.Database.BeginTransactionAsync();

        var profissional = CriarProfissional();
        _contexto.Profissionais.Add(profissional);
        await _contexto.SaveChangesAsync();

        var lia = CriarCliente(profissional.Id, "Lia", TelefoneLia);
        var bia = CriarCliente(profissional.Id, "Bia", TelefoneBia);
        var peEMao = CriarServicoPeEMao(profissional.Id);

        _contexto.Clientes.AddRange(lia, bia);
        _contexto.Servicos.Add(peEMao);
        _contexto.Expedientes.AddRange(CriarExpedientesDeSegundaASexta(profissional.Id));
        await _contexto.SaveChangesAsync();

        var dia = ObterProximoDiaUtil();

        _contexto.Agendamentos.AddRange(
            CriarAgendamento(profissional.Id, lia, peEMao, dia, new TimeOnly(10, 0), StatusAgendamento.Agendado),
            CriarAgendamento(profissional.Id, bia, peEMao, dia, new TimeOnly(16, 0), StatusAgendamento.Agendado),
            CriarAgendamento(profissional.Id, lia, peEMao, dia, new TimeOnly(13, 0), StatusAgendamento.Cancelado));
        await _contexto.SaveChangesAsync();

        await transacao.CommitAsync();

        _logger.LogInformation(
            "Seed de demonstração criado. Login: {Email} / {Senha}. " +
            "Agenda de {Dia:yyyy-MM-dd}: Lia 10:00 (Agendado), Bia 16:00 (Agendado), Lia 13:00 (Cancelado).",
            EmailDemonstracao,
            SenhaDemonstracao,
            dia);
    }

    private Profissional CriarProfissional()
    {
        var profissional = new Profissional
        {
            Nome = "Manicure Demonstração",
            Email = EmailDemonstracao
        };

        profissional.SenhaHash = _passwordHasher.HashPassword(profissional, SenhaDemonstracao);

        return profissional;
    }

    private static Cliente CriarCliente(int profissionalId, string nome, string telefone) => new()
    {
        ProfissionalId = profissionalId,
        Nome = nome,
        Telefone = telefone
    };

    private static Servico CriarServicoPeEMao(int profissionalId) => new()
    {
        ProfissionalId = profissionalId,
        Nome = "Pé e mão",
        DuracaoMinutos = 60,
        Preco = 70.00m
    };

    private static IEnumerable<Expediente> CriarExpedientesDeSegundaASexta(int profissionalId) =>
        new[]
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday
        }
        .Select(dia => new Expediente
        {
            ProfissionalId = profissionalId,
            DiaDaSemana = dia,
            Inicio = new TimeOnly(9, 0),
            Fim = new TimeOnly(18, 0)
        });

    private static Agendamento CriarAgendamento(
        int profissionalId,
        Cliente cliente,
        Servico servico,
        DateOnly dia,
        TimeOnly horario,
        StatusAgendamento status)
    {
        var inicio = dia.ToDateTime(horario);

        return new Agendamento
        {
            ProfissionalId = profissionalId,
            ClienteId = cliente.Id,
            ServicoId = servico.Id,
            Inicio = inicio,
            Fim = inicio.AddMinutes(servico.DuracaoMinutos),
            PrecoAplicado = servico.Preco,
            Status = status
        };
    }

    private static DateOnly ObterProximoDiaUtil()
    {
        var hoje = DateOnly.FromDateTime(FusoDaAgenda.ParaHorarioLocal(DateTime.UtcNow));
        var dia = hoje.AddDays(1);

        while (dia.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            dia = dia.AddDays(1);
        }

        return dia;
    }
}
