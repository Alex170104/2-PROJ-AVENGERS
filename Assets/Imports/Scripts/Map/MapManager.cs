using Imports.Scripts;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;
using Imports.Scripts.Natural_Element;
using Imports.ScriptableObjects.Natural_Elements;

public class MapManager : MonoBehaviour
{

    [SerializeField] public Tilemap WaterTilemap;
    [SerializeField] public Tilemap GroundTilemap;

    private Building building;
    private Building selectedBuildingData;
    private BuildingManager buildingManager;
    private BuildingInstance buildingInstance;
    
    private NaturalElement selectedNaturalElementData;
    
    private bool editMod;
    private bool editNaturalElementMode; 
    [SerializeField] private informationsTiles informationFromTiles;
    
    public GameObject buildingPrefab;
    
    [SerializeField] private Building woodCutterData;
    [SerializeField] private Building stoneQuarryData;
    [SerializeField] private Building inventoryData;
    [SerializeField] private Building houseData;
    [SerializeField] private Building campfireData;
    
    private int buildingCounter = 0;
    
    public GameObject naturalElementPrefab;
    
    [SerializeField] private NaturalElement treeData;
    [SerializeField] private NaturalElement rockData;
    [SerializeField] private NaturalElement waterData;
    
    
    

    //Permet de créer le GO qui va contenir les buildings 
    private void Start()
    {
        InitializeResources();
    }
    private void InitializeResources()
    {
        if (buildingManager == null)
        {
            buildingManager = gameObject.AddComponent<BuildingManager>();
        }
        buildingManager.StartGeneratingResources(this);
    }

    
    //Premièrement récupére une touche du clavier pour choisir le type de bâtiment à placer
    // Ensuite lorsque l'utilisateur clique sur la map, on récupère la position de la souris et on place le bâtiment
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            editNaturalElementMode = false;
            selectedBuildingData = campfireData;
            editMod = true;
            Debug.Log("🔥 Mode placement: Campfire");
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            editNaturalElementMode = false;
            woodCutterData.woodPerSecond = 1;
            woodCutterData.woodStorage = 0;
            woodCutterData.maxWoodStorage = 50;
            woodCutterData.workerWoodCutter = 0;
            woodCutterData.workerWoodCutterRequired = 2;
            selectedBuildingData = woodCutterData;

            editMod = true;
            Debug.Log("🔨 Mode placement: WoodCutter");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            editNaturalElementMode = false;
            stoneQuarryData.stonePerSecond = 1;
            stoneQuarryData.stoneStorage = 0;
            stoneQuarryData.maxStoneStorage = 50;
            stoneQuarryData.workerStoneQuarry = 0;
            stoneQuarryData.workerStoneQuarryRequired = 2;
            selectedBuildingData = stoneQuarryData;
            editMod = true;
            Debug.Log("🪨 Mode placement: StoneQuarry");
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            editNaturalElementMode = false;
            inventoryData.totalWood = 0;
            inventoryData.totalStone = 0;
            inventoryData.maxStorage = 1000;
            inventoryData.workerInventory = 0;
            inventoryData.workerInventoryRequired = 1;
            selectedBuildingData = inventoryData;
            editMod = true;
            Debug.Log("📦 Mode placement: Inventory");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            editNaturalElementMode = false;
            houseData.population = 1;
            houseData.maxPopulation = 4;
            selectedBuildingData = houseData;
            editMod = true;
            Debug.Log("🏠 Mode placement: House");
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            editMod = false;
            Debug.Log("🚫 Mode Information");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            editMod = false;
            selectedNaturalElementData = treeData;
            editNaturalElementMode = true;
            Debug.Log("🌳 Mode placement: Tree");
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            editMod = false;
            selectedNaturalElementData = rockData;
            editNaturalElementMode = true;
            Debug.Log("🪨 Mode placement: Rock");
        }

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            editMod = false;
            selectedNaturalElementData = waterData;
            editNaturalElementMode = true;
            Debug.Log("💧 Mode placement: Water");
        }

        
        if ((!editMod && Input.GetMouseButtonDown(0)) || (!editNaturalElementMode && Input.GetMouseButtonDown(0)))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = GroundTilemap.WorldToCell(mousePos);

            BuildingInstance buildingInstance = GetBuildingInstanceAtPosition(gridPos);
            if (buildingInstance != null)
            {
                informationFromTiles.displayInformations(buildingInstance.name,buildingInstance.building.description,buildingInstance.building.woodPerSecond,buildingInstance.stoneStorage,buildingInstance.building.Type.ToString());
            }
            else
            {
                TileBase tile = GroundTilemap.GetTile(gridPos);
                if (tile != null)
                {
                    Debug.Log("Sprite name: " + tile.name + "  Type: " + GetTypeFromSprite(tile.name));
                }
                else
                {
                    Debug.Log("No sprite found at this position.");
                }
            }
            
        }

        if ((editMod && Input.GetMouseButtonDown(0)) || (editNaturalElementMode && Input.GetMouseButtonDown(0)))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = GroundTilemap.WorldToCell(mousePos);

            if (editNaturalElementMode)
            {
                PlaceNaturalElement(gridPos, selectedNaturalElementData);
                // editNaturalElementMode = false;
            }
            else if (editMod)
            {
                PlaceBuilding(gridPos, selectedBuildingData);
                // editMod = false;
            }
        }
    }
    
    private string GetTypeFromSprite(string spriteName)
    {
        if (spriteName.ToLower().Contains("grass"))
        {
            return "grass";
        }
        if (spriteName.ToLower().Contains("sand"))
        {
            return "sand";
        }
        if (spriteName.ToLower().Contains("water"))
        {
            return "water";
        }
        if (spriteName.ToLower().Contains("road"))
        {
            return "road";
        }
        return string.Empty;
    }
    
    private BuildingInstance GetBuildingInstanceAtPosition(Vector3Int position)
    {
        foreach (var building in buildingManager.buildings)
        {
            if (building.position == position)
            {
                return building;
            }
        }
        return null;
    }
    
    public void PlaceBuilding(Vector3Int gridPosition, Building buildingData)
    {
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return;
        }

        // Check if there is enough population to place the building
        var checkPopulation = buildingManager.CheckPopulation();
        int requiredWorkers = GetRequiredWorkersForBuildingType(buildingData.Type);
        if (checkPopulation.currentPopulation < requiredWorkers)
        {
            Debug.LogError("❌ Pas assez de population pour placer ce bâtiment !");
            return;
        }
        
        GroundTilemap.SetTile(gridPosition, null);

        Vector2 worldPosition = GroundTilemap != null ? GroundTilemap.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

        newBuilding.name = $"{GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        if (instance != null)
        {
            Debug.Log("🏗️ Placement du bâtiment... with sprite: " + buildingData.houseSprite); // OK
            instance.Init(buildingData, gridPosition);
            buildingManager.AddBuilding(instance);
            InitializeResources();

        // Update the Tilemap with the new TileBase
        switch (buildingData.Type)
        {
            case BuildingType.WoodCutter:
                if (buildingData.woodCutterSprite != null && buildingData.woodCutterSprite.Length > 0)
                {
                    GroundTilemap.SetTile(gridPosition, buildingData.woodCutterSprite[0]);
                }
                break;
            case BuildingType.StoneQuarry:
                if (buildingData.stoneQuarrySprite != null && buildingData.stoneQuarrySprite.Length > 0)
                {
                    GroundTilemap.SetTile(gridPosition, buildingData.stoneQuarrySprite[0]);
                }
                break;
            case BuildingType.Inventory:
                if (buildingData.inventorySprite != null && buildingData.inventorySprite.Length > 0)
                {
                    GroundTilemap.SetTile(gridPosition, buildingData.inventorySprite[0]);
                }
                break;
            case BuildingType.House:
                if (buildingData.houseSprite != null && buildingData.houseSprite.Length > 0)
                {
                    GroundTilemap.SetTile(gridPosition, buildingData.houseSprite[0]);
                }
                break;
            case BuildingType.Campfire:
                if (buildingData.campfireSprite != null && buildingData.campfireSprite.Length > 0)
                {
                    GroundTilemap.SetTile(gridPosition, buildingData.campfireSprite[0]);
                }
                break;
        }
    }
    else
    {
        Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
    }
}
    
    private string GetBuildingIcon(string buildingName)
    {
        switch (buildingName)
        {
            case "WoodCutter":
                return "🔨 ";
            case "StoneQuarry":
                return "🪨 ";
            case "Inventory":
                return "📦 ";
            case "House":
                return "🏠 ";
            case "Campfire":
                return "🔥 ";
            default:
                return string.Empty;
        }
    }
    
    private string GetElementIcon(string elementName)
    {
        switch (elementName)
        {
            case "Tree":
                return "🌳 ";
            case "Rock":
                return "🪨 ";
            case "Water":
                return "💧 ";
            default:
                return string.Empty;
        }
    }
    
    public int GetRequiredWorkersForBuildingType(BuildingType buildingType)
    {
        switch (buildingType)
        {
            case BuildingType.WoodCutter:
                return 2; // Adjust based on your requirements
            case BuildingType.StoneQuarry:
                return 2; // Adjust based on your requirements
            case BuildingType.Inventory:
                return 1; // Adjust based on your requirements
            case BuildingType.House:
                return 0; // Houses do not require workers
            default:
                return 0;
        }
    }

    public void PlaceNaturalElement(Vector3Int gridPosition, NaturalElement elementData)
    {
        if (naturalElementPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'naturalElementPrefab' !");
            return;
        }

        GroundTilemap.SetTile(gridPosition, null);

        Vector2 worldPosition =
            GroundTilemap != null ? GroundTilemap.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newElement = Instantiate(naturalElementPrefab, worldPosition, Quaternion.identity);

        newElement.name = $"{GetBuildingIcon(elementData.Type.ToString())}{elementData.Type}_{buildingCounter++}";

        NaturalElementInstance instance = newElement.GetComponent<NaturalElementInstance>();
        if (instance != null)
        {
            instance.Init(elementData, gridPosition);

            switch (elementData.Type)
            {
                case NaturalElementType.Tree:
                    if (elementData.treeSprite != null && elementData.treeSprite.Length > 0)
                    {
                        GroundTilemap.SetTile(gridPosition, elementData.treeSprite[0]);
                    }

                    break;
                case NaturalElementType.Rock:
                    if (elementData.rockSprite != null && elementData.rockSprite.Length > 0)
                    {
                        GroundTilemap.SetTile(gridPosition, elementData.rockSprite[0]);
                    }

                    break;
                case NaturalElementType.Water:
                    if (elementData.waterSprite != null && elementData.waterSprite.Length > 0)
                    {
                        GroundTilemap.SetTile(gridPosition, elementData.waterSprite[0]);
                    }

                    break;
            }
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant NaturalElementInstance !");
        }
    }
}