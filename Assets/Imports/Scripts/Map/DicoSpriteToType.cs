using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Imports.Scripts.Map
{
    public class DicoSpriteToType
    {
        private Dictionary<string, string> dico;

        public DicoSpriteToType()
        {
            var dictionary = new Dictionary<string, string>
            {
                { "Apple", "Grass" },
                { "Banana", "Water" }
            };
        }

        public string GetTypeFromSprite(string spriteName)
        {
            if (dico.TryGetValue(spriteName, out string type))
            {
                return type;
            }
            return null;
        }
    }
}