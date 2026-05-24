namespace ZohoSubscriptions.Integration.Configuration;

public class ZohoSettings
{
    public string ApiBaseUrl { get; set; } = "https://subscriptions.zoho.com/api/v1";
    public string OrganizationId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string TrialPlanCode { get; set; } = "trial-plan";
}
