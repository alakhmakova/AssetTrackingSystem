namespace AssetTrackingSystem.Models;

// A mobile phone asset; all data and validation come from Asset
public class MobilePhone : Asset
{
    public MobilePhone(string brand, string model, DateTime purchaseDate, decimal priceUsd, Office office)
        : base(brand, model, purchaseDate, priceUsd, office)
    {
    }

    public override string Type => "Mobile phone";
}
