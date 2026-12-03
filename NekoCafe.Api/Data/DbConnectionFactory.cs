using Microsoft.Data.SqlClient;

namespace NekoCafeAPI.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("NekoCafeDb")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:NekoCafeDb en appsettings.json.");
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}