namespace ZohoSubscriptions.Integration.Helpers;

public static class ProrationHelper
{
    /// <summary>
    /// Calculates the prorated amount for additional units based on remaining days in the term.
    /// </summary>
    /// <param name="unitPrice">Full price of one unit for the entire term.</param>
    /// <param name="unitsToAdd">Number of units being added.</param>
    /// <param name="termEndDate">End date of the current billing term.</param>
    /// <param name="isMonthly">True if the plan is monthly, false if annual.</param>
    /// <returns>The calculated prorated amount.</returns>
    public static decimal CalculateProratedAmount(decimal unitPrice, int unitsToAdd, DateTime termEndDate, bool isMonthly)
    {
        if (unitsToAdd <= 0) return 0;

        DateTime now = DateTime.UtcNow.Date;
        if (termEndDate.Date <= now) return 0;

        int daysInTerm = isMonthly ? 30 : 365;
        TimeSpan remainingTime = termEndDate.Date - now;
        int remainingDays = (int)remainingTime.TotalDays;

        if (remainingDays <= 0) return 0;
        if (remainingDays > daysInTerm) remainingDays = daysInTerm;

        decimal totalFullPrice = unitPrice * unitsToAdd;
        decimal dailyRate = totalFullPrice / daysInTerm;

        return Math.Round(dailyRate * remainingDays, 2);
    }

    /// <summary>
    /// Gets the number of days in the term based on the plan interval.
    /// </summary>
    public static int GetDaysInTerm(bool isMonthly) => isMonthly ? 30 : 365;
}
