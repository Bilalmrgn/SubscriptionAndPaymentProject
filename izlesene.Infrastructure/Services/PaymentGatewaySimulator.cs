using izlesene.Application.Abstractions.Gateways;
using System;
using System.Threading.Tasks;

namespace izlesene.Infrastructure.Services
{
    public class PaymentGatewaySimulator : IPaymentGatewaySimulator
    {
        public Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            if (request.CardNumber.Length != 16)
            {
                return Task.FromResult(new PaymentResult { IsSuccess = false, ErrorMessage = "Invalid card number." });
            }

            if (string.IsNullOrEmpty(request.ExpiryDate) || request.ExpiryDate.Length != 5 || !request.ExpiryDate.Contains("/"))
            {
                return Task.FromResult(new PaymentResult { IsSuccess = false, ErrorMessage = "Invalid expiry date." });
            }

            var parts = request.ExpiryDate.Split('/');
            if (!int.TryParse(parts[0], out int month) || !int.TryParse(parts[1], out int year))
            {
                return Task.FromResult(new PaymentResult { IsSuccess = false, ErrorMessage = "Invalid expiry date." });
            }

            var lastDayOfMonth = DateTime.DaysInMonth(2000 + year, month);
            var expiryDate = new DateTime(2000 + year, month, lastDayOfMonth);

            if (expiryDate < DateTime.Now)
            {
                return Task.FromResult(new PaymentResult { IsSuccess = false, ErrorMessage = "Card has expired." });
            }

            if (request.Cvc.Length != 3)
            {
                return Task.FromResult(new PaymentResult { IsSuccess = false, ErrorMessage = "Invalid CVC." });
            }

            var random = new Random();
            var isSuccess = random.Next(100) < 90;

            return Task.FromResult(new PaymentResult
            {
                IsSuccess = isSuccess,
                TransactionId = isSuccess ? Guid.NewGuid().ToString() : null,
                ErrorMessage = isSuccess ? null : "Payment failed."
            });
        }
    }
}
