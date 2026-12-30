using AssetTrackingSystem.Models;
using AssetTrackingSystem.Exceptions;
namespace AssetTrackingSystem.Services;

// Converts prices between currencies with the given exchange rates (units per 1 EUR, as the ECB publishes them)
public class CurrencyConverter
{
    private readonly List<CurrencyRate> _rates;

    public CurrencyConverter(List<CurrencyRate> rates)
    {
        _rates = rates;
    }

    // Rate for 1 EUR; EUR itself is always 1. Throws CurrencyRateNotFoundException if the rate is missing
    private decimal GetRate(Currency currency)
    {
        if (currency == Currency.EUR)
        {
            return 1;
        }
        // Currency.SEK.ToString() gives "SEK"
        var rate = _rates.FirstOrDefault(r => r.CurrencyCode == currency.ToString());
        if (rate == null)
        {
            throw new CurrencyRateNotFoundException($"Exchange rate for {currency} not found.");
        }
        return rate.RateFromEur;
    }

    // All ECB rates are against EUR, so convert through EUR: amount / rate(from) * rate(to)
    public decimal Convert(decimal amount, Currency from, Currency to)
    {
        if (from == to)
        {
            return amount;
        }
        return amount / GetRate(from) * GetRate(to);
    }
}
