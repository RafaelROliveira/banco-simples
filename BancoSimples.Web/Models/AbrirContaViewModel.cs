namespace BancoSimples.Web.Models;

public class AbrirContaViewModel
{
    public int ClienteId { get; set; }
    public string NumeroConta { get; set; } = string.Empty;
    public List<Cliente> Clientes { get; set; } = new();
}