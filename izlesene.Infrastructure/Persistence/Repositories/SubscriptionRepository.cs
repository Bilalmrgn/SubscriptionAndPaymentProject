using izlesene.Application.Abstractions.Repositories;
using izlesene.Domain.Entities;
using izlesene.Domain.Enums;
using izlesene.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace izlesene.Infrastructure.Persistence.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext _context;

        public SubscriptionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Subscription?> GetByIdAsync(Guid id)
        {
            return await _context.Subscriptions.FindAsync(id);
        }

        public async Task AddAsync(Subscription subscription)
        {
            await _context.Subscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Subscription subscription)
        {
            _context.Subscriptions.Update(subscription);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync()
        {
            return await _context.Subscriptions
                .Where(s => s.Status == SubscriptionStatus.Active && s.NextBillingDate.Date == DateTime.UtcNow.Date)
                .ToListAsync();
        }

        public async Task<int> GetTotalActiveSubscriptions()
        {
            return await _context.Subscriptions.CountAsync(s => s.Status == SubscriptionStatus.Active);//gets the total active subscription
        }

        public async Task<Subscription?> GetActiveSubscriptionByUserIdAsync(string userId)
        {
            return await _context.Subscriptions
                .Include(s => s.Plan)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == SubscriptionStatus.Active);
        }

        public async Task<IEnumerable<Subscription>> GetAllActiveSubscriptionsDetailsAsync()
        {
            return await _context.Subscriptions
                .Include(s => s.Plan)
                .Include(s => s.User)
                .Where(s => s.Status == SubscriptionStatus.Active)
                .ToListAsync();
        }
    }
}