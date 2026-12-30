using AssetTrackingSystem.Models;
using AssetTrackingSystem.Exceptions;
namespace AssetTrackingSystem.Services;

// Holds the asset list in memory and works with it: add, sort, search, find, remove and local price.
// Does not print anything; errors are reported with exceptions.
public class AssetService
{
    private readonly List<Asset> _assets = new();
    // Next id to give out; ids are never reused, even after a delete
    private int _nextId = 1;
    // null when the exchange rates could not be loaded: local prices are then not available
    private readonly CurrencyConverter? _converter;

    public AssetService(CurrencyConverter? converter = null)
    {
        _converter = converter;
    }

    // true if the list has at least one asset
    public bool HasAssets => _assets.Count > 0;

    // Give the asset the next id and add it to the list; throws ArgumentNullException if asset is null
    public void AddAsset(Asset asset)
    {
        if (asset is null)
        {
            throw new ArgumentNullException(nameof(asset));
        }
        asset.Id = _nextId;
        _nextId++;
        _assets.Add(asset);
    }

    // Sorted by office, then by purchase date
    public List<Asset> GetAssetsSortedByOfficeAndDate()
    {
        return _assets.OrderBy(a => a.Office.Name).ThenBy(a => a.PurchaseDate).ToList();
    }

    // Sorted by type, then by purchase date
    public List<Asset> GetAssetsSortedByTypeAndDate()
    {
        return _assets.OrderBy(a => a.Type).ThenBy(a => a.PurchaseDate).ToList();
    }

    //Sorted by id
    public List<Asset> GetAssetsSortedById()
    {
        return _assets.OrderBy(a => a.Id).ToList();
    }
    // Brand or model contains the text (ignore case); 
    // throw AssetNotFoundException if nothing is found
    // throw ValidationException if the text is empty
    public List<Asset> SearchAssets(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ValidationException("Search string can't be empty");
        }
        text = text.Trim();
        var found = _assets.Where(a => a.Brand.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                  a.Model.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        if (found.Count == 0)
        {
            throw new AssetNotFoundException($"No assets found for \"{text}\".");
        }
        return found;
    }

    // Throw AssetNotFoundException if there is no asset with this id
    public Asset GetAssetById(int id)
    {
        Asset? asset = _assets.FirstOrDefault(a => a.Id == id); // null if not found
        if (asset == null)
        {
            throw new AssetNotFoundException($"Asset with id {id} not found.");
        }
        return asset;
    }

    // Remove the asset with this id; 
    // Throw AssetNotFoundException if there is no asset with this id
    public void RemoveAssetById(int id)
    {
        _assets.Remove(GetAssetById(id));
    }

    // Price in the currency of the asset's office, or null if the exchange rates are not available.
    // Throws ArgumentNullException if asset is null; CurrencyRateNotFoundException if the office currency has no rate
    public decimal? GetLocalPrice(Asset asset)
    {
        if (asset is null)
        {
            throw new ArgumentNullException(nameof(asset));
        }
        if (_converter == null)
        {
            return null;
        }
        return _converter.Convert(asset.PriceUsd, Currency.USD, asset.Office.Currency);
    }

    // Packs what is in memory (the asset list and _nextId) into an AssetData object and returns it.
    // Assets and next id, ready to be saved in the file.
    public AssetData GetData()
    {
        return new AssetData { NextId = _nextId, Assets = GetAssetsSortedById() };
    }

    // Unpacks a ready AssetData back into memory: replaces the asset list and sets _nextId.
    // Throws ArgumentNullException if data is null
    public void LoadData(AssetData data)
    {
        if (data is null)
        {
            throw new ArgumentNullException(nameof(data));
        }
        _assets.Clear(); // readonly forbids replacing the list, but its contents can still change
        _assets.AddRange(data.Assets);
        // Never below the biggest existing id + 1, even if the file was edited by hand
        int maxId = _assets.Count > 0 ? _assets.Max(a => a.Id) : 0;
        _nextId = Math.Max(data.NextId, maxId + 1);
    }
}
