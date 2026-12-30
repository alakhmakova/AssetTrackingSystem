using AssetTrackingSystem.Data;
using AssetTrackingSystem.Services;
using AssetTrackingSystem.UI;

// Entry point: create all objects, connect them and start the app

// Exchange rates from the ECB; without them the app still works, but local prices are shown as N/A
CurrencyConverter? converter = null;
try
{
    converter = new CurrencyConverter(new EcbRateLoader().LoadRates());
}
catch (Exception)
{
    ConsoleMessages.ShowWarning("Could not load exchange rates. Local prices are not available.");
}

AssetService service = new AssetService(converter);
AssetFileStorage storage = new AssetFileStorage("assets.json");
AssetTablePrinter tablePrinter = new AssetTablePrinter(service);
AssetMenu assetMenu = new AssetMenu(service, tablePrinter);
ConsoleUI console = new ConsoleUI(service, storage, assetMenu);
console.Run();
