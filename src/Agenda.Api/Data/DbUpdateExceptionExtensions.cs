using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Data;

public static class DbUpdateExceptionExtensions
{
    private const int ViolacaoDeUnicidade = 2067;
    private const int ViolacaoDeChaveEstrangeira = 787;

    public static bool EhViolacaoDeUnicidade(this DbUpdateException exception) =>
        exception.InnerException is SqliteException erro
        && erro.SqliteExtendedErrorCode == ViolacaoDeUnicidade;

    public static bool EhViolacaoDeChaveEstrangeira(this DbUpdateException exception) =>
        exception.InnerException is SqliteException erro
        && erro.SqliteExtendedErrorCode == ViolacaoDeChaveEstrangeira;
}
