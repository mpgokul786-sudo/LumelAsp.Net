using Dapper;
using MySqlConnector;
using System.Data;

namespace WebApplication1.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public MySqlConnection CreateConnection()
            => new MySqlConnection(_connectionString);

        // INSERT / UPDATE / DELETE
        public async Task<int> ExecuteQuery(string sql, object? parameter = null)
        {
            await using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, parameter);
        }

        // SELECT ONE ROW
        public async Task<T?> SingleQueryAsync<T>(string sql, object? parameter = null)
        {
            await using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<T>(sql, parameter);
        }

        // SELECT MULTIPLE ROWS
        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null)
        {
            await using var connection = CreateConnection();
            return await connection.QueryAsync<T>(sql, parameters);
        }

        // FULL ASYNC TRANSACTION
        public async Task ExecuteTransaction(Func<MySqlTransaction, Task> action)
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await action(transaction);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
