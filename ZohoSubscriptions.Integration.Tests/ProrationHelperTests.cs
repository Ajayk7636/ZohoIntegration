using ZohoSubscriptions.Integration.Helpers;

namespace ZohoSubscriptions.Integration.Tests;

public class ProrationHelperTests
{
    [Fact]
    public void CalculateProratedAmount_Monthly_HalfTerm_ReturnsHalfPrice()
    {
        // Arrange
        decimal unitPrice = 100m;
        int unitsToAdd = 1;
        DateTime termEndDate = DateTime.UtcNow.Date.AddDays(15);
        bool isMonthly = true;

        // Act
        decimal result = ProrationHelper.CalculateProratedAmount(unitPrice, unitsToAdd, termEndDate, isMonthly);

        // Assert
        // 15 days left in 30 day term = 0.5 * 100 = 50
        Assert.Equal(50m, result);
    }

    [Fact]
    public void CalculateProratedAmount_Annual_ReturnsCorrectProration()
    {
        // Arrange
        decimal unitPrice = 365m;
        int unitsToAdd = 1;
        DateTime termEndDate = DateTime.UtcNow.Date.AddDays(100);
        bool isMonthly = false;

        // Act
        decimal result = ProrationHelper.CalculateProratedAmount(unitPrice, unitsToAdd, termEndDate, isMonthly);

        // Assert
        // 100 days left in 365 day term. (365/365)*100 = 100
        Assert.Equal(100m, result);
    }

    [Fact]
    public void CalculateProratedAmount_ZeroUnits_ReturnsZero()
    {
        // Arrange
        decimal unitPrice = 100m;
        int unitsToAdd = 0;
        DateTime termEndDate = DateTime.UtcNow.Date.AddDays(15);
        bool isMonthly = true;

        // Act
        decimal result = ProrationHelper.CalculateProratedAmount(unitPrice, unitsToAdd, termEndDate, isMonthly);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateProratedAmount_PastTerm_ReturnsZero()
    {
        // Arrange
        decimal unitPrice = 100m;
        int unitsToAdd = 1;
        DateTime termEndDate = DateTime.UtcNow.Date.AddDays(-1);
        bool isMonthly = true;

        // Act
        decimal result = ProrationHelper.CalculateProratedAmount(unitPrice, unitsToAdd, termEndDate, isMonthly);

        // Assert
        Assert.Equal(0m, result);
    }
}
