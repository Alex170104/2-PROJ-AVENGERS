using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Preview : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] public Sprite testSprite;
    
    private Tilemap tilemap;
    private infoTiles infoTiles;

    private void Awake()
    {
        tilemap = GameObject.Find("Surface").GetComponent<Tilemap>();
        infoTiles = GameObject.Find("infoTiles").GetComponent<infoTiles>();
        if (tilemap == null)
        {
            Debug.LogError("Tilemap not found in the scene.");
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
        Vector3 worldPosition = tilemap.CellToWorld(gridPosition);
        transform.position = worldPosition;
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