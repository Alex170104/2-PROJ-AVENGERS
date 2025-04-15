using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static Action OnResourceChanged;
    public static Action OnBuildingPlaced;

    public static void TriggerResourceChanged()
    {
        OnResourceChanged?.Invoke();
    }

    public static void TriggerBuildingPlaced()
    {
        OnBuildingPlaced?.Invoke();
    }
}