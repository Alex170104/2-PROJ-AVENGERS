using System.Collections.Generic;
using System.Linq;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class NaturalElementManager : MonoBehaviour
{
    public List<NaturalElementInstance> naturalElements = new List<NaturalElementInstance>();
    
    public void AddNaturalElement(NaturalElementInstance element)
    {
        naturalElements.Add(element);
    }
    
    public List<NaturalElementInstance> GetNaturalElementsByType(NaturalElementType type)
    {
        var listElements = naturalElements
            .Where(b => b.naturalElement.Type == type)
            .ToList();
        return listElements;
    }
}