using izlesene.Domain.Enums;

namespace izlesene.Application.DTOs
{
    public class CreateSubscriptionRequest
    {
        public int PlanId { get; set; }
        public BillingPeriod BillingPeriod { get; set; }
    }
}
