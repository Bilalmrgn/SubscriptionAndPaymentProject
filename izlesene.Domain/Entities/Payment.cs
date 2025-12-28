using System;

namespace izlesene.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid InvoiceId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public bool IsSuccessful { get; set; }
        public string? TransactionId { get; set; }

        public Invoice? Invoice { get; set; }
    }
}