using Microsoft.Extensions.Logging;

namespace Application.Loggers;

public static partial class TransactionLogger
{
    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "O valor de {ParamName} não pode ser negativo: {Value}")]
    public static partial void NonNegativeValue(this ILogger logger, string paramName, decimal value);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Erro ao inserir transação de {ParamName}")]
    public static partial void InsertTransactionError(this ILogger logger, string paramName, Exception ex);
}
