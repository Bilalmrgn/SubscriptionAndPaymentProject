using izlesene.Domain.Enums;
using System;

namespace izlesene.Application.DTOs
{
    public class InvoiceDto
    {
        public Guid Id { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal Amount { get; set; }
        public InvoiceStatus Status { get; set; }
        public DateTime DueDate { get; set; }
    }
}
