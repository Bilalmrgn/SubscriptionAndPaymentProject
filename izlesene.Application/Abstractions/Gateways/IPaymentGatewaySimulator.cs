using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Gateways
{
    public interface IPaymentGatewaySimulator
    {
        Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
    }

    public class PaymentRequest
    {
        public string CardNumber { get; set; } = "";
        public string ExpiryDate { get; set; } = "";
        public string Cvc { get; set; } = "";
        public string CardHolderName { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string? TransactionId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}