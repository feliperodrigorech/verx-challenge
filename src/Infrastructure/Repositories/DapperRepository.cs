using Dapper;
using System.Data;

namespace Infrastructure.Repositories;

public abstract class DapperRepository
{
    public abstract IDbConnection Connection();

    public async Task<T?> FindFirstOrDefaultAsync<T>(string query, object? parameters = null)
    {
        using IDbConnection conn = Connection();
        conn.Open();
        return await conn.QueryFirstOrDefaultAsync<T>(query, parameters);
    }

    public async Task<IEnumerable<T>> FindAsync<T>(string query, object? parameters = null)
    {
        using IDbConnection conn = Connection();
        conn.Open();
        return await conn.QueryAsync<T>(query, parameters);
    }

    public async Task ExecuteAsync(string query, object? parameters = null, CommandType commandType = CommandType.Text)
    {
        using IDbConnection conn = Connection();
        conn.Open();
        await conn.ExecuteAsync(query, parameters, commandType: commandType);
    }

    public async Task<int> InsertAsync(string query, object? parameters = null)
    {
        using IDbConnection conn = Connection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            var rowId = await conn.QuerySingleAsync<int>(query, parameters, transaction);
            transaction.Commit();
            return rowId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}