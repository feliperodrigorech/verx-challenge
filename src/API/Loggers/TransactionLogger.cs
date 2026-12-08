namespace API.Loggers;

public static partial class TransactionLogger
{
    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Ocorreu um erro ao processar a solicitação de débito de transação")]
    public static partial void TransactionDebitPostError(this ILogger logger, Exception ex);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Ocorreu um erro ao processar a solicitação de crédito de transação")]
    public static partial void TransactionCreditPostError(this ILogger logger, Exception ex);
}
