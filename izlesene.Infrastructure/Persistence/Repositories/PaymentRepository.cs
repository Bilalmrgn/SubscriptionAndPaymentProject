using izlesene.Application.Abstractions.Repositories;
using izlesene.Domain.Entities;
using izlesene.Infrastructure.Persistence.Context;
using System.Threading.Tasks;

namespace izlesene.Infrastructure.Persistence.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }
    }
}
