namespace BancoSimples.Web.Models;

public class Movimentacao
{
    public int Id { get; set; }
    public int ContaId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Descricao { get; set; }
    public DateTime DataMovimentacao { get; set; }

}