namespace API.Loggers;

public static partial class BalanceSummaryLogger
{
    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Ocorreu um erro ao processar a solicitação de resumo de saldo")]
    public static partial void BalanceSummaryGetError(this ILogger logger, Exception ex);
}
