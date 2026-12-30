using AssetTrackingSystem.Exceptions;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;

namespace AssetTrackingSystem.UI;

// Menu items for assets: add, list, search and remove
public class AssetMenu
{
    private readonly AssetService _service;
    private readonly AssetTablePrinter _tablePrinter;

    // Offices the user can choose from
    private static readonly List<Office> Offices = new()
    {
        new Office("Sweden", Currency.SEK),
        new Office("USA", Currency.USD),
        new Office("Turkey", Currency.TRY),
    };

    public AssetMenu(AssetService service, AssetTablePrinter tablePrinter)
    {
        _service = service;
        _tablePrinter = tablePrinter;
    }

    // Add assets until the user enters q
    public void AddAssets()
    {
        ConsoleMessages.ShowHeader("To add a new asset - follow the steps | To quit - enter 'Q'");
        try
        {
            while (true)
            {
                try
                {
                    int type = InputHelper.ReadNumberInRange("Type (1-Computer, 2-Mobile phone): ", 1, 2, "Type can't be empty", "Please enter 1 or 2");
                    string brand = InputHelper.ReadTextOrCancel("Enter Brand: ", "Brand can't be empty");
                    string model = InputHelper.ReadTextOrCancel("Enter Model: ", "Model can't be empty");
                    DateTime purchaseDate = InputHelper.ReadDate($"Enter Purchase Date ({InputHelper.DateFormat}): ", "Purchase date can't be empty", $"Date must be in the format {InputHelper.DateFormat} and can't be in the future");
                    decimal priceUsd = InputHelper.ReadPrice("Enter Price in USD: ", "Price can't be empty", "Price must be greater than 0 with at most 2 decimals");
                    Office office = ReadOffice();

                    // Polymorphism: both are stored as Asset
                    Asset asset = type == 1
                        ? new Computer(brand, model, purchaseDate, priceUsd, office)
                        : new MobilePhone(brand, model, purchaseDate, priceUsd, office);

                    _service.AddAsset(asset);
                    ConsoleMessages.ShowSuccess($"The asset \"{asset.Brand} {asset.Model}\" was successfully added to the {asset.Office.Name} office!\n ");
                }
                // Should not happen because input is checked above, but the Asset constructor has the final word
                catch (ValidationException e)
                {
                    ConsoleMessages.ShowError(e.Message);
                }
            }
        }
        catch (UserCancelledException e)
        {
            ConsoleMessages.ShowWarning(e.Message);
        }
    }

    // Show the office list and return the chosen office
    private Office ReadOffice()
    {
        for (int i = 0; i < Offices.Count; i++)
        {
            Console.WriteLine($"{i + 1}-{Offices[i].Name} ({Offices[i].Currency})");
        }
        int choice = InputHelper.ReadNumberInRange($"Select Office 1-{Offices.Count}: ", 1, Offices.Count, "Office can't be empty", $"Please enter a number 1-{Offices.Count}");
        return Offices[choice - 1];
    }

    public void ListAssetsByOffice()
    {
        ListAssets(_service.GetAssetsSortedByOfficeAndDate());
    }

    public void ListAssetsByType()
    {
        ListAssets(_service.GetAssetsSortedByTypeAndDate());
    }

    // Print the list, or a warning if it is empty
    private void ListAssets(List<Asset> assets)
    {
        if (assets.Count == 0)
        {
            ConsoleMessages.ShowWarning("Your asset list is empty.");
            return;
        }
        _tablePrinter.Print(assets);
    }

    // Search by brand or model until the user enters q
    public void SearchAssets()
    {
        if (!_service.HasAssets)
        {
            ConsoleMessages.ShowWarning("No assets to search yet. Add an asset first.");
            return;
        }

        ConsoleMessages.ShowHeader("Search by brand or model | To quit - enter 'Q'");
        try
        {
            while (true)
            {
                try
                {
                    string search = InputHelper.ReadTextOrCancel("Search: ", "Search string can't be empty");
                    _tablePrinter.Print(_service.SearchAssets(search));
                }
                catch (AssetNotFoundException e)
                {
                    ConsoleMessages.ShowWarning(e.Message);
                }
                catch (ValidationException e)
                {
                    ConsoleMessages.ShowWarning(e.Message);
                }
            }
        }
        catch (UserCancelledException e)
        {
            ConsoleMessages.ShowWarning(e.Message);
        }
    }

    // Remove by id: show the asset, ask to confirm; repeat until the user enters q
    public void RemoveAssets()
    {
        if (!_service.HasAssets)
        {
            ConsoleMessages.ShowWarning("No assets to remove yet. Add an asset first.");
            return;
        }

        ConsoleMessages.ShowHeader("Enter the id of the asset to remove | To quit - enter 'Q'");
        try
        {
            // Stop when there is nothing left to remove
            while (_service.HasAssets)
            {
                try
                {
                    int id = InputHelper.ReadId("Enter asset id to remove: ", "Asset id can't be empty", "Asset id must be a whole number greater than 0");
                    Asset asset = _service.GetAssetById(id);
                    _tablePrinter.Print(new List<Asset> { asset });
                    if (InputHelper.ReadYesNo("Remove this asset? (y/n): ", "Answer can't be empty", "Please enter y or n"))
                    {
                        _service.RemoveAssetById(id);
                        ConsoleMessages.ShowSuccess($"The asset \"{asset.Brand} {asset.Model}\" was successfully removed!\n ");
                    }
                    else
                    {
                        ConsoleMessages.ShowWarning("The asset was not removed.\n ");
                    }
                }
                catch (AssetNotFoundException e)
                {
                    ConsoleMessages.ShowWarning(e.Message);
                }
            }
            ConsoleMessages.ShowWarning("Your asset list is empty.");
        }
        catch (UserCancelledException e)
        {
            ConsoleMessages.ShowWarning(e.Message);
        }
    }
}
