using Microsoft.Extensions.Logging;

namespace Infrastructure.Loggers;

public static partial class SqlServerRepositoryLogger
{
    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "Não foi definido a variável de string de conexão")]
    public static partial void StringEmptyConnection(this ILogger logger);
}