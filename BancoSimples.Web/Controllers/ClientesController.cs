using BancoSimples.Web.Services;
using Microsoft.AspNetCore.Mvc;
using BancoSimples.Web.Models;

namespace BancoSimples.Web.Controllers;

public class ClientesController : Controller
{
    private readonly ClienteService _service;

    public ClientesController(ClienteService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        var clientes = _service.ListarTodos();
        return View(clientes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(string nome, string cpf)
    {
        try
        {
            _service.Cadastrar(nome, cpf);
            TempData["MensagemSucesso"] = "Cliente cadastrado com sucesso.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["MensagemErro"] = "Erro ao cadastrar cliente. Verifique se o CPF ja existe.";
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var cliente = _service.ObterPorId(id);

        if (cliente == null)
        {
            TempData["MensagemErro"] = "Clientes não encontrado.";
            return RedirectToAction("Index");
        }

        return View(cliente);
    }

    [HttpPost]
    public IActionResult Edit(Cliente model)
    {
        try
        {
            _service.Atualizar(model.Id, model.Nome, model.Cpf);
            TempData["MensagemSucesso"] = "Cliente atualizado com sucesso.";
            return RedirectToAction("Index");
        }
        catch
        {
            TempData["MensagemErro"] = "Erro ao atualizar cliente. Verifique se o CPF já existe.";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            _service.Excluir(id);
            TempData["MensagemSucesso"] = "Cliente excluído com sucesso.";
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Cliente possui contas vinculadas"))
                TempData["MensagemErro"] = "Não é possível excluir cliente que possui contas vinculadas.";
            else
                TempData["MensagemErro"] = "Erro ao exluir cliente.";
        }

        return RedirectToAction("Index");
    }
}