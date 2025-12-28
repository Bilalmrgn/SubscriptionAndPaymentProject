using izlesene.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Repositories
{
    public interface IInvoiceRepository
    {
        Task<Invoice?> GetByIdAsync(Guid id);
        Task<IEnumerable<Invoice>> GetInvoicesByUserIdAsync(string userId);
        Task AddAsync(Invoice invoice);
        Task<decimal> GetTotalRevenue();
        Task<int> GetInvoicesCreatedThisMonth();
        Task UpdateAsync(Invoice invoice);
    }
}
