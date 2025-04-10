using UnityEngine;

public class tilesType : MonoBehaviour
{
    private string GetTypeFromSprite(string spriteName)
    {
        if (spriteName.ToLower().Contains("grass"))
        { return "grass";}
        if (spriteName.ToLower().Contains("sand"))
        {return "sand";}
        if (spriteName.ToLower().Contains("water"))
        {
            return "water";
        }
        if (spriteName.ToLower().Contains("road"))
        { return "road";}
        return string.Empty;
    }
}
