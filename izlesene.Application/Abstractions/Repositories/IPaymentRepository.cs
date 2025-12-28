using izlesene.Domain.Entities;
using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Repositories
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
    }
}
