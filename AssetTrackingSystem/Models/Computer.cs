namespace AssetTrackingSystem.Models;

// A computer asset; all data and validation come from Asset
public class Computer : Asset
{
    public Computer(string brand, string model, DateTime purchaseDate, decimal priceUsd, Office office)
        : base(brand, model, purchaseDate, priceUsd, office)
    {
    }

    public override string Type => "Computer";
}
