using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Preview : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private Tilemap surface;
    private Tilemap ground;
    private Tilemap falaise;
    private infoTiles infoTiles;

    private void Awake()
    {
        surface = GameObject.Find("Surface").GetComponent<Tilemap>();
        ground = GameObject.Find("Ground").GetComponent<Tilemap>();
        falaise = GameObject.Find("Falaise").GetComponent<Tilemap>();
        infoTiles = GameObject.Find("infoTiles").GetComponent<infoTiles>();
        if (surface == null)
        {
            Debug.LogError("Surface not found in the scene.");
        }
        if (ground == null)
        {
            Debug.LogError("Ground not found in the scene.");
        }
        if (falaise == null)
        {
            Debug.LogError("Falaise not found in the scene.");
        }
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        if (spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer found on the Preview object!");
        }
        if (infoTiles == null)
        {
            Debug.LogError("InfoTiles not found in the scene.");
        }
    }
    
    public void SetPreviewSprite(Sprite sprite)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
        }
    }

    public void UpdatePreview(Vector3Int gridPosition, Building buildingData)
    {
        Vector3 worldPosition = surface.CellToWorld(gridPosition);
        float offsetX = (buildingData.width) * surface.cellSize.x / 2;
        float offsetY = (buildingData.height) * surface.cellSize.y / 2;
        transform.position = new Vector3(worldPosition.x + offsetX, worldPosition.y + offsetY, worldPosition.z);
        if (buildingData.type != BuildingType.Ladder)
        {
            Color color = new Color(1f, 1f, 1f, 0.5f);
            for (int i = 0; i < buildingData.height; i++)
            {
                for (int j = 0; j < buildingData.width; j++)
                {
                    Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                    if (!infoTiles.AvailableZone(positionTest, false))
                    {
                        color = new Color(1f, 0f, 0f, 0.5f);
                    }
                }
            }
            spriteRenderer.color = color;
        }
        else
        {
            if (buildingPlacement.IsLadderPlacementValid(gridPosition, ground, falaise))
            {
                spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);
            }
            else
            {
                spriteRenderer.color = new Color(1f, 0f, 0f, 0.5f);
            }
        }
    }

    public void ShowPreview()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            
        }
    }
    
    public void HidePreview()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
    }
}