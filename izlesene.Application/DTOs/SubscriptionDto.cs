using izlesene.Domain.Enums;
using System;

namespace izlesene.Application.DTOs
{
    public class SubscriptionDto
    {
        public Guid Id { get; set; }
        public string PlanName { get; set; } = "";
        public SubscriptionStatus Status { get; set; }
        public BillingPeriod BillingPeriod { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime NextBillingDate { get; set; }
    }
}