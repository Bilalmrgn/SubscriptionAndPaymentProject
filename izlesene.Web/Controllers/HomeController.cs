using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using izlesene.Web.Models;
using izlesene.Application.Abstractions.Repositories;
using System.Threading.Tasks;

namespace izlesene.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IPlanRepository _planRepository;

    public HomeController(ILogger<HomeController> logger, IPlanRepository planRepository)
    {
        _logger = logger;
        _planRepository = planRepository;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _planRepository.GetAllAsync();
        return View(plans);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}