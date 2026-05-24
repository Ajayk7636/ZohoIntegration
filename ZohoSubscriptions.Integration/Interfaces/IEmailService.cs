namespace ZohoSubscriptions.Integration.Interfaces;

public interface IEmailService
{
    Task SendCredentialsEmailAsync(string email, string displayName, string temporaryPassword);
}
