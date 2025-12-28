using izlesene.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Repositories
{
    public interface ISubscriptionRepository
    {
        Task<Subscription?> GetByIdAsync(Guid id);
        Task AddAsync(Subscription subscription);
        Task UpdateAsync(Subscription subscription);
        Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync();
        Task<int> GetTotalActiveSubscriptions();
        Task<Subscription?> GetActiveSubscriptionByUserIdAsync(string userId);
        Task<IEnumerable<Subscription>> GetAllActiveSubscriptionsDetailsAsync();
    }
}