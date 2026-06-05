namespace GLMS.Api.Services;

// same math as part 2 mvc - moved here cos service request create runs in api now
public class CurrencyCalculator
{
    public decimal ConvertUsdToZar(decimal usdAmount, decimal zarPerUsdRate)
    {
        if (usdAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(usdAmount), "USD amount cannot be negative.");

        if (zarPerUsdRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(zarPerUsdRate), "Exchange rate must be greater than zero.");

        return Math.Round(usdAmount * zarPerUsdRate, 2, MidpointRounding.AwayFromZero);
    }
}

// References (accessed 5 Jun 2026):
// - Math.Round: https://learn.microsoft.com/en-us/dotnet/api/system.math.round
