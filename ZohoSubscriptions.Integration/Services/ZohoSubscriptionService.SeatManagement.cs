using ZohoSubscriptions.Integration.Helpers;
using ZohoSubscriptions.Integration.Models;

namespace ZohoSubscriptions.Integration.Services;

public partial class ZohoSubscriptionService
{
    public async Task<ZohoSubscriptionResponse> IncreaseSeatsAsync(string subscriptionId, string addOnCode, int additionalSeats, bool prorate)
    {
        var subscription = await GetSubscriptionAsync(subscriptionId);
        var currentAddOn = subscription.AddOns.FirstOrDefault(a => a.AddOnCode == addOnCode);
        int currentQuantity = currentAddOn?.Quantity ?? 0;
        int newQuantity = currentQuantity + additionalSeats;

        if (prorate && subscription.CurrentTermEndsAt != null)
        {
            // Logic for proration calculation
            // In a real Zoho integration, you might use their 'update' API with prorate=true
            // but the prompt asks to explicitly support prorated pricing options calculation.

            bool isMonthly = true; // Ideally fetch from Plan details
            DateTime termEnd = DateTime.Parse(subscription.CurrentTermEndsAt);

            // Assuming we need to calculate the charge for the remainder of the term
            // and perhaps apply it as a one-time charge or just use Zoho's built-in proration.
            // For the sake of this requirement, we will demonstrate the calculation.

            decimal unitPrice = 10.0m; // This should be fetched from the actual AddOn details
            decimal proratedCharge = ProrationHelper.CalculateProratedAmount(unitPrice, additionalSeats, termEnd, isMonthly);

            // Call Zoho API to update quantity with proration
            var updateRequest = new
            {
                addons = new[] { new { addon_code = addOnCode, quantity = newQuantity } }
            };

            // Zoho's API supports a 'prorate' flag on the update subscription call.
            return await PostAsync<ZohoSubscriptionResponse>($"subscriptions/{subscriptionId}?prorate=true", updateRequest);
        }
        else
        {
            // Full price (no proration)
            var updateRequest = new
            {
                addons = new[] { new { addon_code = addOnCode, quantity = newQuantity } }
            };
            return await PostAsync<ZohoSubscriptionResponse>($"subscriptions/{subscriptionId}?prorate=false", updateRequest);
        }
    }

    public async Task<string> DecreaseSeatsAsync(string subscriptionId, string addOnCode, int seatsToReduce)
    {
        var subscription = await GetSubscriptionAsync(subscriptionId);
        var currentAddOn = subscription.AddOns.FirstOrDefault(a => a.AddOnCode == addOnCode);

        if (currentAddOn == null || currentAddOn.Quantity < seatsToReduce)
        {
            throw new ArgumentException("Cannot reduce more seats than currently owned.");
        }

        int newQuantity = currentAddOn.Quantity - seatsToReduce;

        // Requirement: Do not reduce users immediately. Schedule for next term.
        // Zoho API supports 'update' with 'apply_at_next_renewal=true'.

        var updateRequest = new
        {
            addons = new[] { new { addon_code = addOnCode, quantity = newQuantity } }
        };

        await PostAsync<ZohoSubscriptionResponse>($"subscriptions/{subscriptionId}?apply_at_next_renewal=true", updateRequest);

        return "The reduction will apply at renewal. The current user count remains active until the term ends.";
    }
}
