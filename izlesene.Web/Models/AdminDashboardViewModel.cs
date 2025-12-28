using System.Collections.Generic;

namespace izlesene.Web.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalActiveSubscriptions { get; set; }
        public decimal TotalRevenue { get; set; }
        public int InvoicesCreatedThisMonth { get; set; }
        public Dictionary<string, int> PlanDistribution { get; set; } = new Dictionary<string, int>();
        public IEnumerable<izlesene.Domain.Entities.Subscription> ActiveSubscriptions { get; set; } = new List<izlesene.Domain.Entities.Subscription>();
    }
}