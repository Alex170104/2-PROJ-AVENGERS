using UnityEngine;
using UnityEngine.Serialization;

public class EditModIndicator : MonoBehaviour
{
    [FormerlySerializedAs("imageObject")] public GameObject editModIndicatorDisplay;

    [SerializeField]
    private MapManager mapManager;

    private void Update()
    {
        // if (mapManager.editMod)
        // {
        //     if (!editModIndicatorDisplay.activeSelf)
        //     {
        //         editModIndicatorDisplay.SetActive(true);
        //     }
        // }
        // else
        // {
        //     if (editModIndicatorDisplay.activeSelf)
        //     {
        //         editModIndicatorDisplay.SetActive(false);
        //     }
        // }
    }
}