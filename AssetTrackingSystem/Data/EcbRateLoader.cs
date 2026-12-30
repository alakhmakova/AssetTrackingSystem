using AssetTrackingSystem.Models;
using System.Globalization;
using System.Xml;
namespace AssetTrackingSystem.Data;

// Downloads today's exchange rates from the European Central Bank (ECB)
public class EcbRateLoader
{
    private const string RatesUrl = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml"; // Exchange rate XML document

    // Throws an exception if there is no internet connection.
    // InvariantCulture: the ECB uses a dot ("10.95"), which must also work on computers with a comma as decimal separator
    public List<CurrencyRate> LoadRates()
    {
        List<CurrencyRate> rates = new();
        // reader will be closed automatically when the method returns, even when exception is thrown
        using XmlTextReader reader = new XmlTextReader(RatesUrl);
        while (reader.Read()) // Goes through the XML document and saves the currency exchange rates to the local list
        {
            if (reader.NodeType == XmlNodeType.Element)
            {
                while (reader.MoveToNextAttribute())
                {
                    if (reader.Name == "currency") // Identifies each currency attribute and saves the currency code and rate as an object
                    {
                        string currencyCode = reader.Value;

                        reader.MoveToNextAttribute();
                        decimal rate = decimal.Parse(reader.Value, CultureInfo.InvariantCulture);
                        rates.Add(new CurrencyRate(currencyCode, rate));
                    }
                }
            }
        }
        return rates;
    }
}
