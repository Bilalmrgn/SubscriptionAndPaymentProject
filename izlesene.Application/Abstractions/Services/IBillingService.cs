using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Services
{
    public interface IBillingService
    {
        Task RunBillingCycleAsync();
    }
}
