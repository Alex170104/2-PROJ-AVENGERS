using UnityEngine;
using UnityEngine.EventSystems;

public class InputBlocker : MonoBehaviour
{
    public static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}