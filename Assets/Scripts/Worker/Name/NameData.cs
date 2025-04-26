using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class NameData : MonoBehaviour
{
    public List<string> names;

    public void LoadNamesFromJson(string filePath)
    {
        if (File.Exists(filePath))
        {
            string jsonContent = File.ReadAllText(filePath);
            NameEntryList nameEntryList = JsonUtility.FromJson<NameEntryList>(jsonContent);

            names = new List<string>();

            foreach (var entry in nameEntryList.entries)
            {
                names.Add(entry.prenoms);
                Debug.Log("PRENOM" + entry.prenoms);
            }
        }
        else
        {
            Debug.LogError($"Le fichier JSON des noms est introuvable : {filePath}");
            names = new List<string>(); // Liste vide par défaut
        }
    }

    public string GetRandomName()
    {
        if (names == null || names.Count == 0)
        {
            Debug.LogWarning("La liste des noms est vide ou non chargée.");
            return "Nom_Inconnu";
        }

        System.Random random = new System.Random();
        return names[random.Next(names.Count)];
    }
}