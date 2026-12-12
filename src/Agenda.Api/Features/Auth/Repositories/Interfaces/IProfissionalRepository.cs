using Agenda.Api.Models;

namespace Agenda.Api.Features.Auth;

public interface IProfissionalRepository
{
    Task<Profissional?>BuscarPorEmailAsync(string email);
    Task AdicionarAsync(Profissional profissional);
    
}
