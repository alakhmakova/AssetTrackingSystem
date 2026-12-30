
using AssetTrackingSystem.Exceptions;
using System.Text.Json.Serialization;
namespace AssetTrackingSystem.Models;

// Base class for all assets: common data, validation and end-of-life status.
// The JSON attributes save the subclass name in "$type", so the file knows whether to create a Computer or a MobilePhone.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Computer), "Computer")]
[JsonDerivedType(typeof(MobilePhone), "MobilePhone")]
public abstract class Asset
{
    // "internal" can be read from anywhere, but set only inside this project (AssetService assigns id)
    [JsonInclude]
    public int Id { get; internal set; }
    //each child will return the own name 
    public abstract string Type { get; }
    public string Brand { get; }
    public string Model { get; }
    public DateTime PurchaseDate { get; }
    // Lifespan is 3 years; calculated from the purchase date, not saved in the file
    [JsonIgnore]
    public DateTime EndOfLife => PurchaseDate.AddYears(3);
    public decimal PriceUsd { get; }
    public Office Office { get; }

    // Validates the data; throws ValidationException if something is wrong. Brand and model are saved without spaces around them.
    protected Asset(string brand, string model, DateTime purchaseDate, decimal priceUsd, Office office)
    {
        if (string.IsNullOrWhiteSpace(brand))
        {
            throw new ValidationException("Asset brand can't be empty");
        }
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ValidationException("Asset model can't be empty");
        }
        if (!IsValidDate(purchaseDate))
        {
            throw new ValidationException("Purchase date can’t be in the future");
        }
        if (!IsValidPrice(priceUsd))
        {
            throw new ValidationException("Price must be greater than 0 with at most 2 decimals");
        }
        if (office is null)
        {
            throw new ValidationException("Office can't be empty");
        }

        Brand = brand.Trim();
        Model = model.Trim();
        PurchaseDate = purchaseDate;
        PriceUsd = priceUsd;
        Office = office;
    }
    public static bool IsValidDate(DateTime purchaseDate)
    {   //compare date without time
        return purchaseDate.Date <= DateTime.Today;
    }
    // Greater than 0 and at most 2 decimals
    public static bool IsValidPrice(decimal price)
    {
        return price > 0 && (Math.Round(price, 2) == price);
    }

    // Red: 3 months or less left (or already expired); Yellow: 6 months or less left; otherwise Normal.
    // "today" is a parameter, so the method can be tested with any date
    public LifeStatus GetStatus(DateTime today)
    {
        if (today >= EndOfLife.AddMonths(-3))
        {
            return LifeStatus.Red;
        }
        else if (today >= EndOfLife.AddMonths(-6))
        {
            return LifeStatus.Yellow;
        }
        else { return LifeStatus.Normal; }
    }
}
