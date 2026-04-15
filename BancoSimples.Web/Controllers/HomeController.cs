using System.Diagnostics;
using BancoSimples.Web.Services;
using Microsoft.AspNetCore.Mvc;
using BancoSimples.Web.Models;

namespace BancoSimples.Web.Controllers;

public class HomeController : Controller
{
    private readonly DashboardService _dashboardService;

    public HomeController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public IActionResult Index()
    {
        var model = _dashboardService.ObterResumo();
        return View(model);
    }
}
