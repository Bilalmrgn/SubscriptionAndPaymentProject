using izlesene.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace izlesene.Web.Models
{
    public class PaymentViewModel
    {
        //paymentViewModel
        [Required] //validation
        public int PlanId { get; set; }

        [Required]
        public BillingPeriod BillingPeriod { get; set; }

        [Required]
        [Display(Name = "Card Holder Name")]
        public string CardHolderName { get; set; } = "";

        [Required]
        [Display(Name = "Card Number")]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "Card number must be 16 digits.")]
        public string CardNumber { get; set; } = "";

        [Required]
        [Display(Name = "Expiry Date (MM/YY)")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$", ErrorMessage = "Invalid Expiry Date (MM/YY)")]
        public string ExpiryDate { get; set; } = "";

        [Required]
        [Display(Name = "CVC")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "CVC must be 3 digits.")]
        public string Cvc { get; set; } = "";

        public decimal Amount { get; set; }
        public string PlanName { get; set; } = "";
    }
}
