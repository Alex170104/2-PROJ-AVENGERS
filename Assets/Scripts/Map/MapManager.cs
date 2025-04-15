using Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;

using ScriptableObjects.Natural_Elements;
using Scripts.PRODUCTION_Buildings;
using Worker;
using Random = UnityEngine.Random;


public class MapManager : MonoBehaviour
{
    [SerializeField] public Tilemap waterTilemap;
    [SerializeField] public Tilemap groundTilemap;
    [SerializeField] public Tilemap surfaceTilemap;
    [SerializeField] public Tilemap playerTilemap;
    [SerializeField] public Tilemap SurfaceTopTilemap;

    private Building building;
    private Building selectedBuildingData;
    private BuildingManager buildingManager;
    private BuildingInstance buildingInstance;
    [SerializeField] private RessourceManager ressourceManager;

    private NaturalElement selectedNaturalElementData;

    private bool editMod;
    private bool editNaturalElementMode;
    
    public GameObject buildingPrefab;
    [SerializeField] private Building woodCutterData;
    [SerializeField] private Building stoneQuarryData;
    [SerializeField] private Building farmBerryData;
    [SerializeField] private Building inventoryData;
    [SerializeField] private Building houseData;
    [SerializeField] private Building campfireData;
    

    public GameObject naturalElementPrefab;
    [SerializeField] public NaturalElement treeData;
    [SerializeField] public NaturalElement rockData;
    [SerializeField] public NaturalElement waterData;
    [SerializeField] public NaturalElement berryData;

    [SerializeField] private placementNaturalElement _placementNaturalElements;
    [SerializeField] private buildingPlacement buildingsPlacement;
    [SerializeField] private tilesType tileType;
    [SerializeField] private SpawnNaturalElements spawnNaturalElements;

    public GameObject workerPrefab;

    private ScriptableObjects.Workers.Worker worker;
    [SerializeField] private ScriptableObjects.Workers.Worker workerData;
    private WorkerManager workerManager;
    
    private Camera mainCamera;
    

    //Permet de créer le GO qui va contenir les buildings 
    private void Start()
    {
        mainCamera = Camera.main;
        spawnNaturalElements.SpawnNaturalElement(-4, 0, 20, 100, 15);
    }
    private void Update()
{
    if (Input.GetKeyDown(KeyCode.Escape))
    {
        editMod = false;
        editNaturalElementMode = false;
        selectedBuildingData = null;
        selectedNaturalElementData = null;
        Debug.Log("🚫 Mode Information désactivé");
    }

    if (Input.GetKeyDown("space"))
    {
        editNaturalElementMode = false;
        selectedBuildingData = campfireData;
        editMod = true;
        Debug.Log("🔥 Mode placement: Campfire");
    }

    if (Input.GetKeyDown(KeyCode.Alpha1))
    {
        editNaturalElementMode = false;
        selectedBuildingData = woodCutterData;
        editMod = true;
        Debug.Log("🔨 Mode placement: WoodCutter");
    }

    if (Input.GetKeyDown(KeyCode.Alpha2))
    {
        editNaturalElementMode = false;
        selectedBuildingData = stoneQuarryData;
        editMod = true;
        Debug.Log("🪨 Mode placement: StoneQuarry");
    }

    if (Input.GetKeyDown(KeyCode.Alpha3))
    {
        editNaturalElementMode = false;
        selectedBuildingData = inventoryData;
        editMod = true;
        Debug.Log("📦 Mode placement: Inventory");
    }

    if (Input.GetKeyDown(KeyCode.Alpha4))
    {
        editNaturalElementMode = false;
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
        selectedNaturalElementData = berryData;
        editNaturalElementMode = true;
        Debug.Log("🍓 Mode placement: BerryBush");
    }

    if (Input.GetKeyDown(KeyCode.Alpha8))
    {
        editMod = false;
        selectedNaturalElementData = waterData;
        editNaturalElementMode = true;
        Debug.Log("💧 Mode placement: Water");
    }

    if (Input.GetKeyDown(KeyCode.Alpha9))
    {
        editNaturalElementMode = false;
        selectedBuildingData = farmBerryData;
        editMod = true;
        Debug.Log("🍓 Mode placement: FarmBerry");
    }

    if ((editMod && Input.GetMouseButtonDown(0)) || (editNaturalElementMode && Input.GetMouseButtonDown(0)))
    {
        Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int gridPos = surfaceTilemap.WorldToCell(mousePos);

        if (editNaturalElementMode)
        {
            Debug.Log("Placement d'un élément naturel");
            // Flemme de faire fonctionner ça alors que ça sert ptet à rien. Signé Gros Lapin
            //_placementNaturalElements.PlaceNaturalElement(gridPos, selectedNaturalElementData, surfaceTilemap);
        }
        else if (editMod)
        {
            Debug.Log("Placement d'un bâtiment");
            buildingsPlacement.PlaceBuilding(gridPos, selectedBuildingData, surfaceTilemap);
        }
    }
}
    
    private Vector3Int GetRandomPositionOnMap()
    {
        int randomX = Random.Range(0, surfaceTilemap.size.x);
        int randomY = Random.Range(0, surfaceTilemap.size.y);
        return new Vector3Int(randomX, randomY, 0);
    }


    public int GetRequiredWorkersForBuildingType(Building buildingData)
    {
        switch (buildingData.Type)
        {
            case BuildingType.WoodCutter:
                return buildingData.workerWoodCutterRequired;
            case BuildingType.StoneQuarry:
                return buildingData.workerStoneQuarryRequired;
            case BuildingType.Inventory:
                return buildingData.workerInventoryRequired;
            case BuildingType.FarmBerry:
                return buildingData.workerFarmBerryRequired;
            default:
                return 0;
        }
    }
}

    