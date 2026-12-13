using Agenda.Api.Data;
using Agenda.Api.Features.Agendamentos;
using Agenda.Api.Features.Auth;
using Agenda.Api.Features.Clientes;
using Agenda.Api.Features.Expedientes;
using Agenda.Api.Features.Servicos;
using Agenda.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;

namespace Agenda.Api.DependencyInjection;

public static class AgendaServiceCollectionExtensions
{
    public static IServiceCollection AddAgendaControllers(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(allowIntegerValues: false)));

        return services;
    }

    public static IServiceCollection AddAgendaSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Cole apenas o token JWT, sem o prefixo Bearer."
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        return services;
    }

    public static IServiceCollection AddAgendaDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AgendaDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        return services;
    }

    public static IServiceCollection AddAgendaFeatures(this IServiceCollection services)
    {
        services.AddScoped<IProfissionalRepository, ProfissionalRepository>();
        services.AddScoped<IPasswordHasher<Profissional>, PasswordHasher<Profissional>>();
        services.AddScoped<AuthService>();
        services.AddScoped<TokenService>();
        services.AddHttpContextAccessor();
        services.AddScoped<ProfissionalAutenticadaService>();

        services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
        services.AddScoped<IExpedienteService, ExpedienteService>();

        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IClienteService, ClienteService>();

        services.AddScoped<IServicoRepository, ServicoRepository>();
        services.AddScoped<IServicoService, ServicoService>();

        services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
        services.AddScoped<IAgendamentoService, AgendamentoService>();
        services.AddSingleton<IWhatsAppLinkBuilder, WhatsAppLinkBuilder>();
        services.AddSingleton<IModeloMensagemAgendamento, ModeloMensagemAgendado>();
        services.AddSingleton<IModeloMensagemAgendamento, ModeloMensagemConcluido>();
        services.AddSingleton<IModeloMensagemAgendamento, ModeloMensagemCancelado>();
        services.AddSingleton<IModeloMensagemAgendamento, ModeloMensagemFaltou>();
        services.AddScoped<IMensagemWhatsAppService, MensagemWhatsAppService>();

        return services;
    }

    public static IServiceCollection AddAgendaAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var chaveJwt = configuration["Jwt:Chave"];
        if (string.IsNullOrWhiteSpace(chaveJwt))
        {
            throw new InvalidOperationException("A chave de assinatura JWT não foi configurada.");
        }

        var chaveJwtBytes = Convert.FromBase64String(chaveJwt);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(chaveJwtBytes),
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}
