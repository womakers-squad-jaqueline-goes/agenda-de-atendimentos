using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Data.Seed;

public static class AgendaSeedExtensions
{
    /// <summary>
    /// Aplica as migrations e cria os dados de demonstração.
    /// Só roda em Development com Seed:Habilitado = true.
    /// </summary>
    public static async Task SeedAgendaAsync(this WebApplication app)
    {
        var habilitado = app.Configuration.GetValue<bool>("Seed:Habilitado");

        if (!app.Environment.IsDevelopment() || !habilitado)
        {
            return;
        }

        using var escopo = app.Services.CreateScope();

        var contexto = escopo.ServiceProvider.GetRequiredService<AgendaDbContext>();
        await contexto.Database.MigrateAsync();

        var seeder = ActivatorUtilities.CreateInstance<DadosDemonstracaoSeeder>(
            escopo.ServiceProvider);
        await seeder.SeedAsync();
    }
}
