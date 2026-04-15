using Oracle.ManagedDataAccess.Client;

namespace BancoSimples.Web.Data;

public class OracleDbContext
{
    private readonly string _connectionString;

    public OracleDbContext(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OracleConnection")
            ?? throw new InvalidOperationException("Connection string OracleConnection não foi encontrada.");
    }

    public OracleConnection CreateConnection()
    {
        return new OracleConnection(_connectionString);
    }
}