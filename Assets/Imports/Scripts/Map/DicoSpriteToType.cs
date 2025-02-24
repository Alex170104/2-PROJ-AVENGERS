using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Imports.Scripts.Map
{
    public static class DicoSpriteToType
    {
        private static Dictionary<string, string> dico;

        static DicoSpriteToType()
        {
            var dictionary = new Dictionary<string, string>
            {
                {"Overworld_353", "Grass"},
                {"Overworld_354", "Grass"},
                {"Overworld_384", "Grass"},
                {"Overworld_386", "Grass"},
                {"Overworld_387", "Grass"},
                {"Overworld_119", "Water"}
            };
        }

        public static string GetTypeFromSprite(string spriteName)
        {
            if (dico.TryGetValue(spriteName, out string type))
            {
                return type;
            }
            return null;
        }
    }
}