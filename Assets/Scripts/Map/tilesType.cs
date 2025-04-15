using System.Collections.Generic;
using UnityEngine;

public class tilesType : MonoBehaviour
{
    private Dictionary<string, string> tileTypeMappings;

    private void Awake()
    {
        // Initialize the dictionary with mappings
        tileTypeMappings = new Dictionary<string, string>
        {
            { "grass", "grass" },
            { "sand", "sand" },
            { "water", "water" },
            { "road", "road" }
        };
    }

    private string GetTypeFromSprite(string spriteName)
    {
        foreach (var mapping in tileTypeMappings)
        {
            if (spriteName.ToLower().Contains(mapping.Key))
            {
                return mapping.Value;
            }
        }

        return string.Empty; // Default if no match is found
    }
}