using izlesene.Application.Abstractions.Repositories;
using izlesene.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace izlesene.Web.Controllers
{
    //authorization role burada verildi
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IPlanRepository _planRepository;

        public AdminController(
            ISubscriptionRepository subscriptionRepository,
            IInvoiceRepository invoiceRepository,
            IPlanRepository planRepository)
        {
            _subscriptionRepository = subscriptionRepository;
            _invoiceRepository = invoiceRepository;
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new AdminDashboardViewModel
            {
                TotalActiveSubscriptions = await _subscriptionRepository.GetTotalActiveSubscriptions(),
                TotalRevenue = await _invoiceRepository.GetTotalRevenue(),
                InvoicesCreatedThisMonth = await _invoiceRepository.GetInvoicesCreatedThisMonth(),
                PlanDistribution = await _planRepository.GetPlanDistribution(),
                ActiveSubscriptions = await _subscriptionRepository.GetAllActiveSubscriptionsDetailsAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Plans()
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> EditPlan(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null)
            {
                return NotFound();
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> EditPlan(izlesene.Domain.Entities.Plan plan)
        {
            if (ModelState.IsValid)
            {
                var existingPlan = await _planRepository.GetByIdAsync(plan.Id);
                if (existingPlan != null)
                {
                    existingPlan.MonthlyPrice = plan.MonthlyPrice;
                    existingPlan.AnnualPrice = plan.AnnualPrice;
                    // Name and other properties can be updated here if needed
                    
                    await _planRepository.UpdateAsync(existingPlan);
                    return RedirectToAction(nameof(Plans));
                }
            }
            return View(plan);
        }
    }
}
