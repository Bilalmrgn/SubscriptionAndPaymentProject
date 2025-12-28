using izlesene.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace izlesene.Application.Abstractions.Services
{
    public interface ISubscriptionService
    {
        Task CreateSubscriptionAsync(string userId, int planId, BillingPeriod billingPeriod);
        Task ChangePlanAsync(Guid subscriptionId, int newPlanId);
        Task CancelSubscriptionAsync(Guid subscriptionId);
        Task<DTOs.ProrationResult> CalculateProrationAsync(Guid subscriptionId, int newPlanId);
    }
}
