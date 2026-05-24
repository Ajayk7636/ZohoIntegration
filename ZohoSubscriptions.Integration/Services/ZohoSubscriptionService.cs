using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using ZohoSubscriptions.Integration.Configuration;
using ZohoSubscriptions.Integration.Exceptions;
using ZohoSubscriptions.Integration.Helpers;
using ZohoSubscriptions.Integration.Interfaces;
using ZohoSubscriptions.Integration.Models;

namespace ZohoSubscriptions.Integration.Services;

public partial class ZohoSubscriptionService : IZohoSubscriptionService
{
    private readonly HttpClient _httpClient;
    private readonly ZohoSettings _settings;
    private readonly IEmailService _emailService;

    public ZohoSubscriptionService(
        HttpClient httpClient,
        IOptions<ZohoSettings> settings,
        IEmailService emailService)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _emailService = emailService;
    }

    public async Task<ZohoSubscriptionResponse> RegisterTrialAsync(CustomerDto customer)
    {
        // 1. Create/Find Customer in Zoho
        var customerId = await GetOrCreateCustomerAsync(customer);

        // 2. Create 3-day Trial Subscription
        var subscriptionRequest = new
        {
            customer_id = customerId,
            plan_code = _settings.TrialPlanCode,
            starts_at = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            trial_days = 3
        };

        var response = await PostAsync<ZohoSubscriptionResponse>("subscriptions", subscriptionRequest);

        // 3. Trigger Email regardless of payment status (trials usually don't have payment upfront)
        await _emailService.SendCredentialsEmailAsync(customer.Email, customer.DisplayName, "Welcome123!");

        return response;
    }

    public async Task<ZohoSubscriptionResponse> CreateSubscriptionAsync(string customerId, string planCode, List<SubscriptionAddOnDto>? addOns = null)
    {
        var subscriptionRequest = new
        {
            customer_id = customerId,
            plan_code = planCode,
            starts_at = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            addons = addOns?.Select(a => new { addon_code = a.AddOnCode, quantity = a.Quantity })
        };

        return await PostAsync<ZohoSubscriptionResponse>("subscriptions", subscriptionRequest);
    }

    private async Task<string> GetOrCreateCustomerAsync(CustomerDto customer)
    {
        // Simplified: always creating a new customer for this demo
        var customerRequest = new
        {
            display_name = customer.DisplayName,
            email = customer.Email,
            first_name = customer.FirstName,
            last_name = customer.LastName,
            company_name = customer.CompanyName
        };

        var response = await PostAsync<ZohoCustomerResponse>("customers", customerRequest);
        return response.CustomerId;
    }

    public async Task<ZohoSubscriptionResponse> GetSubscriptionAsync(string subscriptionId)
    {
        return await GetAsync<ZohoSubscriptionResponse>($"subscriptions/{subscriptionId}");
    }

    // Helper methods for API calls
    private async Task<T> PostAsync<T>(string endpoint, object data)
    {
        var response = await _httpClient.PostAsJsonAsync(endpoint, data);
        return await HandleResponseAsync<T>(response);
    }

    private async Task<T> GetAsync<T>(string endpoint)
    {
        var response = await _httpClient.GetAsync(endpoint);
        return await HandleResponseAsync<T>(response);
    }

    private async Task<T> HandleResponseAsync<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new ZohoApiException($"Zoho API error: {error}", response.StatusCode);
        }

        var zohoResponse = await response.Content.ReadFromJsonAsync<ZohoResponse<T>>();
        if (zohoResponse == null || (zohoResponse.Code != 0 && zohoResponse.Code != 200))
        {
            throw new ZohoApiException(zohoResponse?.Message ?? "Unknown Zoho error", (HttpStatusCode)response.StatusCode);
        }

        // Zoho returns nested objects based on the request.
        // This mapping logic needs to be robust for production.
        if (zohoResponse.Subscription != null) return zohoResponse.Subscription;
        if (zohoResponse.Customer != null) return (T)(object)zohoResponse.Customer;

        throw new ZohoApiException("Response data was missing expected fields.");
    }
}
