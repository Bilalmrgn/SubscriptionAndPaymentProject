using izlesene.Application.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace izlesene.Web.Controllers
{
    [Authorize]
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly UserManager<IdentityUser> _userManager;

        public InvoiceController(IInvoiceService invoiceService, UserManager<IdentityUser> userManager)
        {
            _invoiceService = invoiceService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var invoices = await _invoiceService.GetInvoicesForUserAsync(user.Id);
            return View(invoices);
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var invoice = await _invoiceService.GetInvoiceDetailAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }
            return View(invoice);
        }
    }
}