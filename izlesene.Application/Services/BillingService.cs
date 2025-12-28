using izlesene.Application.Abstractions.Gateways;
using izlesene.Application.Abstractions.Repositories;
using izlesene.Application.Abstractions.Services;
using izlesene.Domain.Entities;
using izlesene.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace izlesene.Application.Services
{
    public class BillingService : IBillingService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IInvoiceService _invoiceService;
        private readonly IPaymentGatewaySimulator _paymentGateway;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public BillingService(
            ISubscriptionRepository subscriptionRepository,
            IInvoiceService invoiceService,
            IPaymentGatewaySimulator paymentGateway,
            IPaymentRepository paymentRepository,
            IInvoiceRepository invoiceRepository)
        {
            _subscriptionRepository = subscriptionRepository;
            _invoiceService = invoiceService;
            _paymentGateway = paymentGateway;
            _paymentRepository = paymentRepository;
            _invoiceRepository = invoiceRepository;
        }

        public async Task RunBillingCycleAsync()
        {
            var activeSubscriptions = await _subscriptionRepository.GetActiveSubscriptionsAsync();

            foreach (var subscription in activeSubscriptions)
            {
                var unpaidInvoice = await _invoiceService.GenerateInvoiceAsync(subscription.Id);

                var paymentRequest = new PaymentRequest
                {
                    Amount = unpaidInvoice.Amount,
                    // In a real application, you would retrieve saved card details
                    CardHolderName = "Test User",
                    CardNumber = "1111222233334444",
                    Cvc = "123",
                    ExpiryDate = "12/25"
                };

                var paymentResult = await _paymentGateway.ProcessPaymentAsync(paymentRequest);

                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    InvoiceId = unpaidInvoice.Id,
                    Amount = unpaidInvoice.Amount,
                    IsSuccessful = paymentResult.IsSuccess,
                    PaymentDate = DateTime.UtcNow,
                    TransactionId = paymentResult.TransactionId
                };

                await _paymentRepository.AddAsync(payment);

                if (paymentResult.IsSuccess)
                {
                    unpaidInvoice.Status = InvoiceStatus.Paid;
                    subscription.NextBillingDate = subscription.BillingPeriod == BillingPeriod.Monthly
                        ? subscription.NextBillingDate.AddMonths(1)
                        : subscription.NextBillingDate.AddYears(1);
                }
                else
                {
                    unpaidInvoice.Status = InvoiceStatus.Failed;
                    subscription.Status = SubscriptionStatus.PastDue;
                }

                await _subscriptionRepository.UpdateAsync(subscription);
            }
        }
    }
}