using Microsoft.Extensions.Logging;

namespace Infrastructure.Loggers;

public static partial class QueueLogger
{
    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "Não foi definido a variável de HostName dos parâmetros do RabbitMQ")]
    public static partial void StringEmptyHostNameQueue(this ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "A transação para ser processada é inválida")]
    public static partial void InvalidTransactionMessage(this ILogger logger);


    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "A transação para ser processada não possui valores de Crédito ou Débito válidos")]
    public static partial void InvalidTransaction(this ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "Não foi definido a variável de UserName dos parâmetros do RabbitMQ")]
    public static partial void StringEmptyUserNameQueue(this ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "Não foi definido a variável de Password dos parâmetros do RabbitMQ")]
    public static partial void StringEmptyPasswordQueue(this ILogger logger);
}