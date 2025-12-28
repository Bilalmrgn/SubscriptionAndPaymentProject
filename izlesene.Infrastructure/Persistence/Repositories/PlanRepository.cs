using izlesene.Application.Abstractions.Repositories;
using izlesene.Domain.Entities;
using izlesene.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace izlesene.Infrastructure.Persistence.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _context;

        public PlanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _context.Plans.FindAsync(id);
        }

        public async Task<IEnumerable<Plan>> GetAllAsync()
        {
            return await _context.Plans.ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetPlanDistribution()
        {
            return await _context.Subscriptions
                .Where(s => s.Status == izlesene.Domain.Enums.SubscriptionStatus.Active && s.Plan != null)
                .GroupBy(s => s.Plan!.Name)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }

        public async Task UpdateAsync(Plan plan)
        {
            _context.Plans.Update(plan);
            await _context.SaveChangesAsync();
        }
    }
}