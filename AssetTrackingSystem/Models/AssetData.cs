using System;

namespace AssetTrackingSystem.Models;

// What is saved to the JSON file: all assets and the next free id
public class AssetData
{
    public int NextId { get; set; } = 1;
    public List<Asset> Assets { get; set; } = new();
}
