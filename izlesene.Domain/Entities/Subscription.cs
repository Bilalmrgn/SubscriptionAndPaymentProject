using izlesene.Domain.Enums;
using System;
using System.Collections.Generic;

namespace izlesene.Domain.Entities
{
    public class Subscription
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = "";
        public int PlanId { get; set; }
        public SubscriptionStatus Status { get; set; }
        public BillingPeriod BillingPeriod { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime NextBillingDate { get; set; }
        public DateTime? CanceledAt { get; set; }

        public Plan? Plan { get; set; }
        public Microsoft.AspNetCore.Identity.IdentityUser? User { get; set; }
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}