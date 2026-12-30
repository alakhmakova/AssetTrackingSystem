using AssetTrackingSystem.Exceptions;
namespace AssetTrackingSystem.Models;

// A company office: country name and the currency of its local prices
public class Office
{
    public Office(string name, Currency currency)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("Office name can't be empty");
        }
        Name = name.Trim();
        Currency = currency;
    }

    public string Name { get; }
    public Currency Currency { get; }
}
