namespace BancoSimples.Web.Models;

public class ContaListagemViewModel
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCliente { get; set; } = string.Empty;
    public string NumeroConta { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public DateTime DataCriacao { get; set; }
}