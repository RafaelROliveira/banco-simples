using BancoSimples.Web.Data;
using BancoSimples.Web.Models;
using Oracle.ManagedDataAccess.Client;

namespace BancoSimples.Web.Services;

public class DashboardService
{
    private readonly OracleDbContext _db;

    public DashboardService(OracleDbContext db)
    {
        _db = db;
    }

    public DashboardViewModel ObterResumo()
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        var model = new DashboardViewModel();

        using (var command = new OracleCommand("SELECT COUNT(*) FROM CLIENTES", connection))
        {
            model.TotalClientes = Convert.ToInt32(command.ExecuteScalar());
        }

        using (var command = new OracleCommand("SELECT COUNT(*) FROM CONTAS", connection))
        {
            model.TotalContas = Convert.ToInt32(command.ExecuteScalar());
        }

        using (var command = new OracleCommand("SELECT NVL(SUM(SALDO), 0) FROM CONTAS", connection))
        {
            model.SaldoTotal = Convert.ToDecimal(command.ExecuteScalar());
        }

        using (var command = new OracleCommand("SELECT COUNT(*) FROM MOVIMENTACOES", connection))
        {
            model.TotalMovimentacoes = Convert.ToInt32(command.ExecuteScalar());
        }

        return model;
    }
}