namespace izlesene.Application.DTOs
{
    public class ProrationResult
    {
        public decimal AmountToPay { get; set; }
        public decimal RefundAmount { get; set; }
        public decimal NewPlanPrice { get; set; }
        public string NewPlanName { get; set; } = "";
        public string OldPlanName { get; set; } = "";
        public int RemainingDays { get; set; }
    }
}
