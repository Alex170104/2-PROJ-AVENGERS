using UnityEngine;

public class icones : MonoBehaviour
{
    public string GetBuildingIcon(string buildingName)
    {
        switch (buildingName)
        {
            case "WoodCutter":
                return "🔨 ";
            case "StoneQuarry":
                return "🪨 ";
            case "Inventory":
                return "📦 ";
            case "House":
                return "🏠 ";
            case "Campfire":
                return "🔥 ";
            case "FarmBerry":
                return "🍓 ";
            default:
                return string.Empty;
        }
    }
    
    public string GetWorkerIcon(string workerName)
    {
        switch (workerName)
        {
            case "Worker":
                return "👷 ";
            default:
                return string.Empty;
        }
    }

    public string GetElementIcon(string elementName)
    {
        switch (elementName)
        {
            case "Tree":
                return "🌳 ";
            case "Rock":
                return "🪨 ";
            case "Water":
                return "💧 ";
            case "BerryBush":
                return "🍓 ";
            default:
                return string.Empty;
        }
    } 
}
