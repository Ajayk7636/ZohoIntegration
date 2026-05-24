using ZohoSubscriptions.Integration.Models;

namespace ZohoSubscriptions.Integration.Interfaces;

public interface IZohoSubscriptionService
{
    Task<ZohoSubscriptionResponse> RegisterTrialAsync(CustomerDto customer);
    Task<ZohoSubscriptionResponse> CreateSubscriptionAsync(string customerId, string planCode, List<SubscriptionAddOnDto>? addOns = null);
    Task<ZohoSubscriptionResponse> IncreaseSeatsAsync(string subscriptionId, string addOnCode, int additionalSeats, bool prorate);
    Task<string> DecreaseSeatsAsync(string subscriptionId, string addOnCode, int seatsToReduce);
    Task<ZohoSubscriptionResponse> ChangePlanAsync(string subscriptionId, string newPlanCode);
    Task<ZohoSubscriptionResponse> GetSubscriptionAsync(string subscriptionId);
}
