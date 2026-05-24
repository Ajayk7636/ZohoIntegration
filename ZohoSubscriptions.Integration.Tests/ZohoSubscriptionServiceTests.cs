using Moq;
using Moq.Protected;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ZohoSubscriptions.Integration.Configuration;
using ZohoSubscriptions.Integration.Interfaces;
using ZohoSubscriptions.Integration.Models;
using ZohoSubscriptions.Integration.Services;

namespace ZohoSubscriptions.Integration.Tests;

public class ZohoSubscriptionServiceTests
{
    private readonly Mock<HttpMessageHandler> _handlerMock;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly ZohoSubscriptionService _service;

    public ZohoSubscriptionServiceTests()
    {
        _handlerMock = new Mock<HttpMessageHandler>();
        var httpClient = new HttpClient(_handlerMock.Object)
        {
            BaseAddress = new Uri("https://subscriptions.zoho.com/api/v1/")
        };

        var settings = Options.Create(new ZohoSettings
        {
            TrialPlanCode = "trial-plan"
        });

        _emailServiceMock = new Mock<IEmailService>();

        _service = new ZohoSubscriptionService(httpClient, settings, _emailServiceMock.Object);
    }

    [Fact]
    public async Task RegisterTrialAsync_Successful_SendsEmail()
    {
        // Arrange
        var customer = new CustomerDto { Email = "test@example.com", DisplayName = "Test User" };

        // Mock Customer creation response
        _handlerMock.Protected()
            .SetupSequence<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(new { code = 0, customer = new { customer_id = "CUST123" } })
            })
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(new { code = 0, subscription = new { subscription_id = "SUB123" } })
            });

        // Act
        var result = await _service.RegisterTrialAsync(customer);

        // Assert
        Assert.Equal("SUB123", result.SubscriptionId);
        _emailServiceMock.Verify(x => x.SendCredentialsEmailAsync(customer.Email, customer.DisplayName, It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task DecreaseSeatsAsync_ReturnsCorrectMessage()
    {
        // Arrange
        string subId = "SUB123";
        string addOnCode = "SEATS";

        // Mock GetSubscription
        _handlerMock.Protected()
            .SetupSequence<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(new { code = 0, subscription = new { subscription_id = subId, addons = new[] { new { addon_code = addOnCode, quantity = 10 } } } })
            })
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(new { code = 0, subscription = new { subscription_id = subId } })
            });

        // Act
        var message = await _service.DecreaseSeatsAsync(subId, addOnCode, 2);

        // Assert
        Assert.Contains("reduction will apply at renewal", message);
    }
}
