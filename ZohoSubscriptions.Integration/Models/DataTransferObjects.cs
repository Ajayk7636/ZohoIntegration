namespace ZohoSubscriptions.Integration.Models;

public class CustomerDto
{
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
}

public class SubscriptionDto
{
    public string SubscriptionId { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string PlanCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? CurrentTermStartsAt { get; set; }
    public DateTime? CurrentTermEndsAt { get; set; }
    public List<SubscriptionAddOnDto> AddOns { get; set; } = new();
}

public class SubscriptionAddOnDto
{
    public string AddOnCode { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class PlanDto
{
    public string PlanCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Interval { get; set; } = string.Empty; // monthly, yearly
}

public class AddOnDto
{
    public string AddOnCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
