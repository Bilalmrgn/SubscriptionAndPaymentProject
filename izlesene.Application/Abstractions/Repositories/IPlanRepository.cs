using izlesene.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Repositories
{
    public interface IPlanRepository
    {
        Task<Plan?> GetByIdAsync(int id);
        Task<IEnumerable<Plan>> GetAllAsync();
        Task<Dictionary<string, int>> GetPlanDistribution();
        Task UpdateAsync(Plan plan);
    }
}