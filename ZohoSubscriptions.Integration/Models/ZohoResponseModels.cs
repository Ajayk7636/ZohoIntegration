using System.Text.Json.Serialization;

namespace ZohoSubscriptions.Integration.Models;

public class ZohoResponse<T>
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("customer")]
    public T? Customer { get; set; }

    [JsonPropertyName("subscription")]
    public T? Subscription { get; set; }

    // Zoho API often returns the object directly or under a key.
    // This is a simplified wrapper.
}

public class ZohoCustomerResponse
{
    [JsonPropertyName("customer_id")]
    public string CustomerId { get; set; } = string.Empty;

    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}

public class ZohoSubscriptionResponse
{
    [JsonPropertyName("subscription_id")]
    public string SubscriptionId { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("current_term_starts_at")]
    public string? CurrentTermStartsAt { get; set; }

    [JsonPropertyName("current_term_ends_at")]
    public string? CurrentTermEndsAt { get; set; }

    [JsonPropertyName("addons")]
    public List<ZohoAddOnResponse> AddOns { get; set; } = new();
}

public class ZohoAddOnResponse
{
    [JsonPropertyName("addon_code")]
    public string AddOnCode { get; set; } = string.Empty;

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
}
