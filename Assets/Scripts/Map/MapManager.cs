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
    private bool infoMod;
    
    public GameObject buildingPrefab;
    [SerializeField] private Building woodCutterData;
    [SerializeField] private Building stoneQuarryData;
    [SerializeField] private Building farmBerryData;
    [SerializeField] private Building inventoryData;
    [SerializeField] private Building houseData;
    [SerializeField] private Building campfireData;
    [SerializeField] private Building marketPlaceData;
    

    public GameObject naturalElementPrefab;
    [SerializeField] public NaturalElement treeData;
    [SerializeField] public NaturalElement rockData;
    [SerializeField] public NaturalElement waterData;
    [SerializeField] public NaturalElement berryData;

    [SerializeField] private placementNaturalElement _placementNaturalElements;
    [SerializeField] private buildingPlacement buildingsPlacement;
    [SerializeField] private tilesType tileType;
    [SerializeField] private SpawnNaturalElements spawnNaturalElements;
    [SerializeField] private SpawnWorkers spawnWorkers;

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
        spawnWorkers.SpawnWorker(-4, 0, 20, 10);
        if (buildingManager == null)
        {
            buildingManager = FindObjectOfType<BuildingManager>();
        }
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

        if (Input.GetKeyDown(KeyCode.Space))
        {
            editNaturalElementMode = false;
            selectedBuildingData = marketPlaceData;
            editMod = true;
            Debug.Log("🏪 Mode placement: MarketPlace");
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

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            editNaturalElementMode = false;
            selectedBuildingData = farmBerryData;
            editMod = true;
            Debug.Log("🍓 Mode placement: FarmBerry");
        }
        
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            editMod = false;
            editNaturalElementMode = false;
            infoMod = true;
            Debug.Log("🔍 Mode vérification: Peut-on monter de niveau ?");
        }

        if ((editMod && Input.GetMouseButtonDown(0)) || (editNaturalElementMode && Input.GetMouseButtonDown(0)) || (infoMod && Input.GetMouseButtonDown(0)))
        {
            Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = surfaceTilemap.WorldToCell(mousePos);

            if (editNaturalElementMode)
            {
                Debug.Log("Placement d'un élément naturel");
                _placementNaturalElements.PlaceNaturalElement(gridPos, selectedNaturalElementData, surfaceTilemap);
            }
            else if (editMod)
            {
                Debug.Log("Placement d'un bâtiment");
                buildingsPlacement.PlaceBuilding(gridPos, selectedBuildingData, surfaceTilemap);
            }
            else if (infoMod)
            {
                Debug.Log("Vérification de la possibilité de monter de niveau");
                buildingManager.LvlUpCheck(gridPos);
            }
        }
    }
}

    