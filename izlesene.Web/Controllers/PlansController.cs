using izlesene.Application.Abstractions.Repositories;
using izlesene.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace izlesene.Web.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlansController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }
    }
}