namespace BancoSimples.Web.Models;

public class ExtratoViewModel
{
    public int ContaId { get; set; }
    public List<Movimentacao> Movimentacoes { get; set; } = new();
}