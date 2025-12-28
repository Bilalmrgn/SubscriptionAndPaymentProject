using izlesene.Application.DTOs;
using izlesene.Web.Models;

namespace izlesene.Web.Models
{
    public class ChangePlanViewModel
    {
        public ProrationResult Proration { get; set; } = new ProrationResult();
        public int NewPlanId { get; set; }
        public PaymentViewModel? Payment { get; set; }
    }
}
