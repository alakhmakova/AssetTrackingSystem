namespace AssetTrackingSystem.Exceptions;

// Thrown when there is no exchange rate for a currency
public class CurrencyRateNotFoundException : Exception
{
    public CurrencyRateNotFoundException()
        : base("Exchange rate not found.") { }

    public CurrencyRateNotFoundException(string message)
        : base(message) { }

    public CurrencyRateNotFoundException(string message, Exception innerException)
        : base(message, innerException) { }
}
