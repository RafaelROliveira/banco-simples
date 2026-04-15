namespace BancoSimples.Web.Models;

public class DashboardViewModel
{
    public int TotalClientes { get; set; }
    public int TotalContas { get; set; }
    public decimal SaldoTotal { get; set; }
    public int TotalMovimentacoes { get; set; }
}