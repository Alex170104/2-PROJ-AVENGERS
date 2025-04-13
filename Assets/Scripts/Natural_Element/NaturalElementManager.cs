using System.Collections.Generic;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.Natural_Element;
using UnityEngine;

public class NaturalElementManager : MonoBehaviour
{
    public List<NaturalElementInstance> naturalElements = new List<NaturalElementInstance>();
    
    public void AddNaturalElement(NaturalElementInstance element)
    {
        naturalElements.Add(element);
    }
    
    public List<NaturalElement> GetNaturalElementsByType(NaturalElementType type)
    {
        return naturalElements.FindAll(e => e.naturalElement.Type == type).ConvertAll(e => e.naturalElement);
    }
    
    public NaturalElementInstance IsNaturalElementAtPosition(Vector3Int position)
    {
        foreach (var element in naturalElements)
        {
            if (element.position == position)
            {
                return element;
            }
        }
        return null;
    }
}