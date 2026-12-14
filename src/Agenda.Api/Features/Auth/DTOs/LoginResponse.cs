namespace Agenda.Api.Features.Auth;

public class LoginResponse
{
    public string Token {get; set;} = string.Empty;
    public DateTimeOffset ExpiraEm {get; set;}
}
