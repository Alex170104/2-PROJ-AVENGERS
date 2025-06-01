using System.Collections.Generic;
using ScriptableObjects.Natural_Elements;
using Scripts.GameTime;
using Scripts.Natural_Element;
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
    private Advancement advancement;
    private buildingPlacement buildingPlacement;
    private RessourceManager ressourceManager;
    private GameTimeManager gameTimeManager;

    private void Awake()
    {
        surface = GameObject.Find("Surface").GetComponent<Tilemap>();
        ground = GameObject.Find("Ground").GetComponent<Tilemap>();
        falaise = GameObject.Find("Falaise").GetComponent<Tilemap>();
        infoTiles = GameObject.Find("infoTiles").GetComponent<infoTiles>();
        advancement = GameObject.Find("Advancement").GetComponent<Advancement>();
        buildingPlacement = GameObject.Find("MapManager").GetComponent<buildingPlacement>();
        ressourceManager = GameObject.Find("ResourceManager").GetComponent<RessourceManager>();
        gameTimeManager = GameObject.Find("GameTimeManager").GetComponent<GameTimeManager>();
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
        if (advancement == null)
        {
            Debug.LogError("Advancement not found in the scene.");
        }
        if (buildingPlacement == null)
        {
            Debug.LogError("BuildingPlacement not found in the scene.");
        }
        if (ressourceManager == null)
        {
            Debug.LogError("RessourceManager not found in the scene.");
        }
        if (gameTimeManager == null)
        {
            Debug.LogError("GameTimeManager not found in the scene.");
        }
    }
    
    public void SetPreviewSprite(Sprite sprite)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
        }
    }

    public void UpdatePreview(Vector3Int gridPosition, Building buildingData, NaturalElement naturalElementData = null, List<Vector3Int> listPosNoVerif = null, bool verifRessources = false)
    {
        Vector3 worldPosition = surface.CellToWorld(gridPosition);
        // Partie Building
        if (buildingData != null && naturalElementData == null)
        {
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
                        if (!infoTiles.AvailableZone(positionTest, false, listPosNoVerif))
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
        else if (naturalElementData != null && buildingData == null)
        {
            // Partie NaturalElement
            float offsetX = (naturalElementData.width) * surface.cellSize.x / 2;
            float offsetY = (naturalElementData.height) * surface.cellSize.y / 2;
            transform.position = new Vector3(worldPosition.x + offsetX, worldPosition.y + offsetY, worldPosition.z);
            if (naturalElementData.Type == NaturalElementType.Tree) {
                transform.position = new Vector3(worldPosition.x + offsetX, worldPosition.y + 1 + offsetY, worldPosition.z);
            } else if (naturalElementData.Type == NaturalElementType.Wheat) {
                transform.position = new Vector3(worldPosition.x + offsetX, worldPosition.y + 0.5f + offsetY, worldPosition.z);
            }
            Color color = new Color(1f, 1f, 1f, 0.5f);
            for (int i = 0; i < naturalElementData.height; i++)
            {
                for (int j = 0; j < naturalElementData.width; j++)
                {
                    Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                    if (!infoTiles.AvailableZone(positionTest, true))
                    {
                        color = new Color(1f, 0f, 0f, 0.5f);
                    }
                }
            }
            spriteRenderer.color = color;
        }
        else
        {
            Debug.LogError("BuildingData and NaturalElementData are null.");
        }
        if (!advancement.isFirstBridgeBuildCompleted() && buildingPlacement.GetNumberIsland(gridPosition) == 2 ||
            !advancement.isSecondBridgeBuildCompleted() && buildingPlacement.GetNumberIsland(gridPosition) == 3)
        {
            Color color = new Color(1f, 0f, 0f, 0.5f);
            spriteRenderer.color = color;
        }
        
        // Si pas assez de ressources
        if (verifRessources && !buildingPlacement.HasEnoughResources(buildingData))
        {
            Color color = new Color(1f, 0f, 0f, 0.5f);
            spriteRenderer.color = color;
        }
        
        // Si max batiment atteint
        if (buildingData != null && listPosNoVerif == null &&
            ((buildingData.type == BuildingType.Forgery && ressourceManager.forgesList.Length >= 1) ||
            (buildingData.type == BuildingType.Inventory && ressourceManager.inventoriesList.Length >= 4) ||
            (buildingData.type == BuildingType.MarketPlace && ressourceManager.marketPlace.Length >= 1)))
        {
            Color color = new Color(1f, 0f, 0f, 0.5f);
            spriteRenderer.color = color;
        }
        
        // Si non deplacement et nuit
        if (listPosNoVerif == null && (gameTimeManager.hours < gameTimeManager.dayBegin || gameTimeManager.hours >= gameTimeManager.dayEnd))
        {
            Color color = new Color(1f, 0f, 0f, 0.5f);
            spriteRenderer.color = color;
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