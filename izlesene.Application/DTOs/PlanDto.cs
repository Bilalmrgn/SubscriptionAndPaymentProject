namespace izlesene.Application.DTOs
{
    public class PlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal MonthlyPrice { get; set; }
        public decimal AnnualPrice { get; set; }
    }
}