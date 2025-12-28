using izlesene.Application.Abstractions.Repositories;
using izlesene.Application.Abstractions.Services;
using izlesene.Application.DTOs;
using izlesene.Domain.Entities;
using izlesene.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace izlesene.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IPlanRepository _planRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository, ISubscriptionRepository subscriptionRepository, IPlanRepository planRepository)
        {
            _invoiceRepository = invoiceRepository;
            _subscriptionRepository = subscriptionRepository;
            _planRepository = planRepository;
        }

        public async Task<Invoice> GenerateInvoiceAsync(Guid subscriptionId)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
            if (subscription == null)
            {
                throw new Exception("Subscription not found.");
            }

            var plan = await _planRepository.GetByIdAsync(subscription.PlanId);
            if (plan == null)
            {
                throw new Exception("Plan not found.");
            }

            var amount = subscription.BillingPeriod == BillingPeriod.Monthly ? plan.MonthlyPrice : plan.AnnualPrice;

            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                SubscriptionId = subscriptionId,
                InvoiceDate = DateTime.UtcNow,
                Amount = amount,
                Status = InvoiceStatus.Unpaid,
                DueDate = DateTime.UtcNow.AddDays(7)
            };

            await _invoiceRepository.AddAsync(invoice);
            return invoice;
        }

        public async Task<InvoiceDto?> GetInvoiceDetailAsync(Guid invoiceId)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
            if (invoice == null)
            {
                return null;
            }

            return new InvoiceDto
            {
                Id = invoice.Id,
                InvoiceDate = invoice.InvoiceDate,
                Amount = invoice.Amount,
                Status = invoice.Status,
                DueDate = invoice.DueDate
            };
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoicesForUserAsync(string userId)
        {
            var invoices = await _invoiceRepository.GetInvoicesByUserIdAsync(userId);
            return invoices.Select(invoice => new InvoiceDto
            {
                Id = invoice.Id,
                InvoiceDate = invoice.InvoiceDate,
                Amount = invoice.Amount,
                Status = invoice.Status,
                DueDate = invoice.DueDate
            });
        }
    }
}
