namespace BancoSimples.Web.Models;

public class Conta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string NumeroConta { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public DateTime DataCriacao { get; set; }
}