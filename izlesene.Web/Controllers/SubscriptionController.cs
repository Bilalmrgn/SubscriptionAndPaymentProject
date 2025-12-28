using izlesene.Application.Abstractions.Gateways;
using izlesene.Application.Abstractions.Repositories;
using izlesene.Application.Abstractions.Services;
using izlesene.Domain.Entities;
using izlesene.Domain.Enums;
using izlesene.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace izlesene.Web.Controllers
{
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IPlanRepository _planRepository;
        private readonly IPaymentGatewaySimulator _paymentGateway;
        private readonly IInvoiceService _invoiceService;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IInvoiceRepository _invoiceRepository;

        public SubscriptionController(
            ISubscriptionService subscriptionService,
            IPlanRepository planRepository,
            IPaymentGatewaySimulator paymentGateway,
            IInvoiceService invoiceService,
            IPaymentRepository paymentRepository,
            ISubscriptionRepository subscriptionRepository,
            UserManager<IdentityUser> userManager,
            IInvoiceRepository invoiceRepository)
        {
            _subscriptionService = subscriptionService;
            _planRepository = planRepository;
            _paymentGateway = paymentGateway;
            _invoiceService = invoiceService;
            _paymentRepository = paymentRepository;
            _subscriptionRepository = subscriptionRepository;
            _userManager = userManager;
            _invoiceRepository = invoiceRepository;
        }




        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(user.Id);

            if (subscription == null)
            {
                return View("NoSubscription");
            }

            return View(subscription);
        }

        [HttpGet]
        public async Task<IActionResult> Subscribe(int planId, int period)
        {
            var user = await _userManager.GetUserAsync(User);
            var activeSubscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(user.Id);

            if (activeSubscription != null)
            {
                // User already has a subscription, redirect to Change Plan
                return RedirectToAction("ChangePlan", new { newPlanId = planId });
            }

            var plan = await _planRepository.GetByIdAsync(planId);
            if (plan == null)
            {
                return NotFound();
            }

            var model = new PaymentViewModel
            {
                PlanId = planId,
                BillingPeriod = (BillingPeriod)period,
                PlanName = plan.Name,
                Amount = period == 0 ? plan.MonthlyPrice : plan.AnnualPrice
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            // 1. Validate Payment
            var paymentRequest = new PaymentRequest
            {
                CardHolderName = model.CardHolderName,
                CardNumber = model.CardNumber,
                Cvc = model.Cvc,
                ExpiryDate = model.ExpiryDate,
                Amount = model.Amount
            };

            var paymentResult = await _paymentGateway.ProcessPaymentAsync(paymentRequest);

            if (!paymentResult.IsSuccess)
            {
                ModelState.AddModelError("", paymentResult.ErrorMessage ?? "Payment failed.");
                return View(model);
            }

            // 2. Create Subscription
            try
            {
                await _subscriptionService.CreateSubscriptionAsync(user.Id, model.PlanId, model.BillingPeriod);
                
                // Get the created subscription (assuming user has only one active)
               var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(user.Id);

                // 3. Generate Invoice
                var invoice = await _invoiceService.GenerateInvoiceAsync(subscription.Id);

                // 4. Record Payment
                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    InvoiceId = invoice.Id,
                    Amount = invoice.Amount,
                    IsSuccessful = true,
                    PaymentDate = DateTime.UtcNow,
                    TransactionId = paymentResult.TransactionId
                };

                await _paymentRepository.AddAsync(payment);

                // 5. Update Invoice Status
                invoice.Status = InvoiceStatus.Paid;
                await _invoiceRepository.UpdateAsync(invoice);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error creating subscription: " + ex.Message);
                return View(model);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ChangePlan(int newPlanId)
        {
            var user = await _userManager.GetUserAsync(User);
            var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(user.Id);

            if (subscription == null)
            {
                return RedirectToAction("Index");
            }

            var proration = await _subscriptionService.CalculateProrationAsync(subscription.Id, newPlanId);

            var model = new ChangePlanViewModel
            {
                Proration = proration,
                NewPlanId = newPlanId,
                Payment = proration.AmountToPay > 0 ? new PaymentViewModel { Amount = proration.AmountToPay } : null
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePlan(ChangePlanViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(user.Id);

            if (subscription == null)
            {
                return RedirectToAction("Index");
            }

            if (model.Proration.AmountToPay > 0)
            {
                // Validate Payment if amount > 0
                // Note: We are not validating the full model here because PaymentViewModel inside might have required fields
                // We should manually validate payment fields if Payment is not null
                // For simplicity, let's assume if Payment is passed, we check it.
                
                if (string.IsNullOrEmpty(model.Payment?.CardNumber) || string.IsNullOrEmpty(model.Payment?.Cvc))
                {
                     ModelState.AddModelError("", "Payment details are required.");
                     // Re-calculate proration for view
                     model.Proration = await _subscriptionService.CalculateProrationAsync(subscription.Id, model.NewPlanId);
                     return View(model);
                }

                var paymentRequest = new PaymentRequest
                {
                    CardHolderName = model.Payment.CardHolderName,
                    CardNumber = model.Payment.CardNumber,
                    Cvc = model.Payment.Cvc,
                    ExpiryDate = model.Payment.ExpiryDate,
                    Amount = model.Proration.AmountToPay
                };

                var paymentResult = await _paymentGateway.ProcessPaymentAsync(paymentRequest);
                if (!paymentResult.IsSuccess)
                {
                    ModelState.AddModelError("", paymentResult.ErrorMessage ?? "Payment failed.");
                    model.Proration = await _subscriptionService.CalculateProrationAsync(subscription.Id, model.NewPlanId);
                    return View(model);
                }
                
                // Record Payment (Logic similar to Subscribe but we need to create Invoice first)
                // Since ChangePlanAsync doesn't create invoice, we do it here manually for the difference
                 var invoice = new Invoice
                {
                    Id = Guid.NewGuid(),
                    SubscriptionId = subscription.Id,
                    InvoiceDate = DateTime.UtcNow,
                    Amount = model.Proration.AmountToPay,
                    Status = InvoiceStatus.Paid,
                    DueDate = DateTime.UtcNow
                };
                await _invoiceRepository.AddAsync(invoice);

                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    InvoiceId = invoice.Id,
                    Amount = invoice.Amount,
                    IsSuccessful = true,
                    PaymentDate = DateTime.UtcNow,
                    TransactionId = paymentResult.TransactionId
                };
                await _paymentRepository.AddAsync(payment);
            }

            //change plan
            await _subscriptionService.ChangePlanAsync(subscription.Id, model.NewPlanId);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(Guid id)
        {
            await _subscriptionService.CancelSubscriptionAsync(id);
            return RedirectToAction("Index");
        }
    }
}