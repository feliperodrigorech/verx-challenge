using Microsoft.Extensions.Logging;

namespace Application.Loggers;

public static partial class BalanceSummaryLogger
{
    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Erro ao inserir ou atualizar o resumo de saldo")]
    public static partial void InsertOrUpdateBalanceSummaryError(this ILogger logger, Exception ex);
}
