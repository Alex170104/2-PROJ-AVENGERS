using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingPreview : MonoBehaviour
{
    [SerializeField] private Tilemap surface;
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private Material validPlacementMaterial;
    [SerializeField] private Material invalidPlacementMaterial;

    private GameObject previewObject;
    private Renderer previewRenderer;

    private void Start()
    {
        previewObject = Instantiate(buildingPrefab);
        previewRenderer = previewObject.GetComponent<Renderer>();
        SetPreviewMaterial(validPlacementMaterial);
        previewObject.SetActive(false);
    }

    public void ShowPreview()
    {
        previewObject.SetActive(true);
    }

    public void HidePreview()
    {
        previewObject.SetActive(false);
    }

    public void UpdatePreviewPosition(Vector3Int gridPosition, bool isValid)
    {
        previewObject.transform.position = surface.CellToWorld(gridPosition);
        SetPreviewMaterial(isValid ? validPlacementMaterial : invalidPlacementMaterial);
    }

    private void SetPreviewMaterial(Material material)
    {
        if (previewRenderer != null)
        {
            previewRenderer.material = material;
        }
    }
}