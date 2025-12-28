using izlesene.Domain.Enums;
using System;
using System.Collections.Generic;

namespace izlesene.Domain.Entities
{
    public class Invoice
    {
        public Guid Id { get; set; }
        public Guid SubscriptionId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal Amount { get; set; }
        public InvoiceStatus Status { get; set; }
        public DateTime DueDate { get; set; }

        public Subscription? Subscription { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}