using ZohoSubscriptions.Integration.Models;

namespace ZohoSubscriptions.Integration.Services;

public partial class ZohoSubscriptionService
{
    public async Task<ZohoSubscriptionResponse> ChangePlanAsync(string subscriptionId, string newPlanCode)
    {
        var updateRequest = new
        {
            plan_code = newPlanCode
        };

        // Plan changes are often prorated by default in Zoho, but can be configured.
        return await PostAsync<ZohoSubscriptionResponse>($"subscriptions/{subscriptionId}", updateRequest);
    }
}
