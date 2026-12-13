using Agenda.Api.Data.Seed;
using Agenda.Api.DependencyInjection;
using Agenda.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAgendaControllers()
    .AddAgendaSwagger()
    .AddAgendaDatabase(builder.Configuration)
    .AddAgendaFeatures()
    .AddAgendaAuthentication(builder.Configuration);

var app = builder.Build();

await app.SeedAgendaAsync();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }