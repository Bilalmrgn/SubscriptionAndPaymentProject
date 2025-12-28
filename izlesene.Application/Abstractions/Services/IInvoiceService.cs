using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using izlesene.Application.DTOs;
using izlesene.Domain.Entities;

namespace izlesene.Application.Abstractions.Services
{
    public interface IInvoiceService
    {
        Task<Invoice> GenerateInvoiceAsync(Guid subscriptionId);
        Task<IEnumerable<InvoiceDto>> GetInvoicesForUserAsync(string userId);
        Task<InvoiceDto?> GetInvoiceDetailAsync(Guid invoiceId);
    }
}
