using BancoSimples.Web.Services;
using BancoSimples.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace BancoSimples.Web.Controllers;

public class ContasController : Controller
{
    private readonly ContaService _contaService;
    private readonly ClienteService _clienteService;

    public ContasController(ContaService contaService, ClienteService clienteService)
    {
        _contaService = contaService;
        _clienteService = clienteService;
    }

    public IActionResult Index()
    {
        var contas = _contaService.ListarComClientes();
        return View(contas);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new AbrirContaViewModel
        {
            Clientes = _clienteService.ListarTodos()
        };

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Create(AbrirContaViewModel model)
    {
        try
        {
            _contaService.AbrirConta(model.ClienteId, model.NumeroConta);
            TempData["MensagemSucesso"] = "Conta aberta com sucesso.";
        }
        catch
        {
            TempData["MensagemErro"] = "Erro ao abrir conta. Verifique se o número da conta já existe.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Depositar(int contaId, decimal valor, string descricao)
    {
        try
        {
            _contaService.Depositar(contaId, valor, descricao);
            TempData["MensagemSucesso"] = "Depósito realizado com sucesso.";
        }
        catch
        {
            TempData["MensagemErro"] = "Erro ao realizar depósito.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Sacar(int contaId, decimal valor, string descricao)
    {
        try
        {
            _contaService.Sacar(contaId, valor, descricao);
            TempData["MensagemSucesso"] = "Saque realizado com sucesso.";
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Saldo insuficiente"))
                TempData["MensagemErro"] = "Saldo insuficiente para realizar o saque.";
            else
                TempData["MensagemErro"] = "Erro ao realizar saque.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Transferir(int origemId, int destinoId, decimal valor)
    {
        try
        {
            _contaService.Transferir(origemId, destinoId, valor);
            TempData["MensagemSucesso"] = "Transferência realizada com sucesso.";
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Saldo insuficiente"))
                TempData["MensagemErro"] = "Saldo insuficiente para realizar a transferência.";
            else
                TempData["MensagemErro"] = "Erro ao realizar transferência.";
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Extrato(int contaId = 0)
    {
        var viewModel = new ExtratoViewModel
        {
            ContaId = contaId,
            Movimentacoes = contaId > 0
            ? _contaService.ObterExtrato(contaId)
            : new List<Movimentacao>()
        };

        return View("Extrato", viewModel);
    }

    [HttpPost]
    [ActionName("Extrato")]
    public IActionResult ExtratoPost(int contaId)
    {
        var viewModel = new ExtratoViewModel
        {
            ContaId = contaId,
            Movimentacoes = _contaService.ObterExtrato(contaId)
        };

        return View("Extrato", viewModel);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var conta = _contaService.ObterContaParaEdicao(id);

        if (conta == null)
        {
            TempData["MensagemErro"] = "Conta não encontrada.";
            return RedirectToAction("Index");
        }

        return View(conta);
    }

    [HttpPost]
    public IActionResult Edit(EditarContaViewModel model)
    {
        try
        {
            _contaService.AtualizarConta(model.Id, model.NumeroConta);
            TempData["MensagemSucesso"] = "Conta atualizada com sucesso.";
        }
        catch
        {
            TempData["MensagemErro"] = "Erro ao atualizada conta. Verifique se o número da conta já existe.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            _contaService.ExcluirConta(id);
            TempData["MensagemSucesso"] = "Conta excluída com sucesso.";
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("saldo maior que zero"))
                TempData["MensagemErro"] = "Não é possível excluir conta com saldo maior que zero.";
            else if (ex.Message.Contains("movimentações vinculadas"))
                TempData["MensagemErro"] = "Não é possível excluir conta com movimentações vinculadas.";
            else
                TempData["MensagemErro"] = "Erro ao excluir conta.";
        }

        return RedirectToAction("Index");
    }
}

