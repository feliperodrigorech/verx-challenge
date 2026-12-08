using Infrastructure.Loggers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Infrastructure.Repositories;

public class SqlServerRepository(
    string? _connectionString,
    ILogger _logger
) : DapperRepository
{
    public override IDbConnection Connection()
    {
        if (_connectionString is null or "")
        {
            _logger.StringEmptyConnection();
            throw new InvalidOperationException("Connection string is null or empty.");
        }

        return new SqlConnection(_connectionString);
    }
}
