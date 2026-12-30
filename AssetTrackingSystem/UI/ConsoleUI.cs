using AssetTrackingSystem.Exceptions;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;

namespace AssetTrackingSystem.UI;

// Main menu: shows the options and calls the menu for the chosen item; loads and saves the assets file
public class ConsoleUI
{
    private readonly AssetService _service;
    private readonly AssetFileStorage _storage;
    private readonly AssetMenu _assetMenu;

    public ConsoleUI(AssetService service, AssetFileStorage storage, AssetMenu assetMenu)
    {
        _service = service;
        _storage = storage;
        _assetMenu = assetMenu;
    }

    public void Run()
    {
        ConsoleMessages.ShowHeader("COMPANY ASSET TRACKING SYSTEM");
        // Load saved assets on start
        LoadAssetsFromFile();
        try
        {
            // Menu-based system: repeat until the user enters 0
            bool run = true;
            while (run)
            {
                Console.WriteLine();
                Console.WriteLine("1-Add an Asset");
                Console.WriteLine("2-List Assets by Office");
                Console.WriteLine("3-List Assets by Type");
                Console.WriteLine("4-Search Assets");
                Console.WriteLine("5-Remove an Asset");
                Console.WriteLine("0-Quit");

                string menuOption = InputHelper.ReadText("Select Option 0-5: ", "Menu option can't be empty");

                switch (menuOption)
                {
                    case "1":
                        _assetMenu.AddAssets();
                        SaveAssetsToFile();
                        break;
                    case "2":
                        _assetMenu.ListAssetsByOffice();
                        break;
                    case "3":
                        _assetMenu.ListAssetsByType();
                        break;
                    case "4":
                        _assetMenu.SearchAssets();
                        break;
                    case "5":
                        _assetMenu.RemoveAssets();
                        SaveAssetsToFile();
                        break;
                    case "0":
                        ConsoleMessages.ShowInfo("Thank you for using this application");
                        run = false;
                        break;
                    default:
                        ConsoleMessages.ShowError("Invalid menu option. Select 0-5.");
                        break;
                }
            }
        }
        // Console.ReadLine() returns null only when the input stream is closed:
        // Ctrl+Z then Enter (Windows) / Ctrl+D (Linux, macOS), or redirected input (dotnet run < input.txt) has ended
        catch (InputClosedException e)
        {
            ConsoleMessages.ShowWarning(e.Message);
        }
    }

    // Load assets from the file; on error start with an empty list
    private void LoadAssetsFromFile()
    {
        try
        {
            AssetData data = _storage.Load();
            _service.LoadData(data);
            if (data.Assets.Count > 0)
            {
                ConsoleMessages.ShowSuccess($"{data.Assets.Count} assets loaded from file");
            }
            else
            {
                ConsoleMessages.ShowSuccess("No saved assets found. Starting with an empty list.");
            }
        }
        catch (DataFileException e) { ConsoleMessages.ShowWarning(e.Message + " Starting with an empty list."); }
    }

    // Save all assets; show an error if the file can't be written
    private void SaveAssetsToFile()
    {
        try
        {
            _storage.Save(_service.GetData());
        }
        catch (DataFileException e) { ConsoleMessages.ShowError(e.Message); }
    }
}
