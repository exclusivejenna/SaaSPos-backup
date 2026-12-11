
using Microsoft.Data.SqlClient;
namespace TenantManagement.Services;


public class SqlServerDatabaseCreator
{
    private readonly IConfiguration _configuration;
    public SqlServerDatabaseCreator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task CreateDatabaseAsync(string databaseName)
    {
        // Connect to SQL Server master database
        var connectionString =
            _configuration.GetConnectionString("DefaultConn");

        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        };

        await using var connection =
            new SqlConnection(builder.ConnectionString);

        await connection.OpenAsync();

        // Database names are generated internally.
        // Escape SQL identifier characters.
        var safeDatabaseName =
            "[" + databaseName.Replace("]", "]]") + "]";

        var sql = $"""
            IF DB_ID(@databaseName) IS NULL
            BEGIN
                CREATE DATABASE {safeDatabaseName}
            END
            """;

        await using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "@databaseName", databaseName);
        await command.ExecuteNonQueryAsync();
    }
}
