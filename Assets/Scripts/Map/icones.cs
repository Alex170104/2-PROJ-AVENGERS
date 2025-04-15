using System.Collections.Generic;
using UnityEngine;

public class icones : MonoBehaviour
{
    private readonly Dictionary<string, string> buildingIcons = new Dictionary<string, string>
    {
        { "WoodCutter", "🔨 " },
        { "StoneQuarry", "🪨 " },
        { "Inventory", "📦 " },
        { "House", "🏠 " },
        { "Campfire", "🔥 " },
        { "FarmBerry", "🍓 " }
    };

    private readonly Dictionary<string, string> workerIcons = new Dictionary<string, string>
    {
        { "Worker", "👷 " }
    };

    private readonly Dictionary<string, string> elementIcons = new Dictionary<string, string>
    {
        { "Tree", "🌳 " },
        { "Rock", "🪨 " },
        { "Water", "💧 " },
        { "BerryBush", "🍓 " }
    };

    public string GetBuildingIcon(string buildingName)
    {
        return buildingIcons.TryGetValue(buildingName, out var icon) ? icon : string.Empty;
    }

    public string GetWorkerIcon(string workerName)
    {
        return workerIcons.TryGetValue(workerName, out var icon) ? icon : string.Empty;
    }

    public string GetElementIcon(string elementName)
    {
        return elementIcons.TryGetValue(elementName, out var icon) ? icon : string.Empty;
    }
}