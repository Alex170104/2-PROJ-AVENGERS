using Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;
using ScriptableObjects.Natural_Elements;
using Scripts.PRODUCTION_Buildings;
using Worker;

public class MapManager : MonoBehaviour
{
    [SerializeField] public Tilemap waterTilemap;
    [SerializeField] public Tilemap groundTilemap;
    [SerializeField] public Tilemap surfaceTilemap;
    [SerializeField] public Tilemap falaiseTilemap;
    [SerializeField] public Tilemap interditeTilemap;
    [SerializeField] public Tilemap interditeHauteur2Tilemap;

    private Building building;
    private Building selectedBuildingData;
    private BuildingManager buildingManager;
    private BuildingInstance buildingInstance;
    public infoTiles infoTiles;
    public InfoBuilding infoBuilding;
    [SerializeField] private RessourceManager ressourceManager;

    private NaturalElement selectedNaturalElementData;

    private bool editMod;
    private bool editNaturalElementMode;
    private bool lvlUPMod;
    private bool infoMod;

    private string buildingChoose=null;
    
    public GameObject buildingPrefab;
    [SerializeField] private Building woodCutterData;
    [SerializeField] private Building stoneQuarryData;
    [SerializeField] private Building farmBerryData;
    [SerializeField] private Building inventoryData;
    [SerializeField] private Building houseData;
    [SerializeField] private Building marketPlaceData;
    [SerializeField] private Building wellData;
    [SerializeField] private Building forgeryData;
    [SerializeField] private Building wheatFarmData;
    [SerializeField] private Building inConstructionData;
    [SerializeField] private Building mineralQuerryData;
    [SerializeField] private Building windMillData;
    [SerializeField] private Building henHouseData;
    [SerializeField] private Building cowData;
    [SerializeField] private Building pigPenData;
    [SerializeField] private Building pathData;
    [SerializeField] private Building ladderData;
    [SerializeField] private Building millData;
    [SerializeField] private Building chickencoopData;

    public GameObject naturalElementPrefab;
    [SerializeField] public NaturalElement treeData;
    [SerializeField] public NaturalElement rockData;
    [SerializeField] public NaturalElement berryData;
    [SerializeField] public NaturalElement wheatData;
    [SerializeField] public NaturalElement ironData;
    [SerializeField] public NaturalElement goldData;
    [SerializeField] public NaturalElement diamondData;
    

    [SerializeField] private placementNaturalElement _placementNaturalElements;
    [SerializeField] private buildingPlacement buildingsPlacement;
    [SerializeField] private SpawnNaturalElements spawnNaturalElements;
    [SerializeField] private SpawnWorkers spawnWorkers;

    public GameObject workerPrefab;

    private ScriptableObjects.Workers.Worker worker;
    [SerializeField] private ScriptableObjects.Workers.Worker workerData;
    private WorkerManager workerManager;
    
    private Camera mainCamera;
    private Preview preview;
    private Vector3 mouseRightDownPosition;
    private bool rightMousePressed = false;
    private float deplacementRightMouse = 5f;
    

    //Permet de créer le GO qui va contenir les buildings 
    private void Start()
    {
        mainCamera = Camera.main;
        spawnNaturalElements.SpawnNaturalElement(-9, 17, 50, 100, 50, 50, 2);
        spawnNaturalElements.SpawnNaturalElement(100, 17, 30, 20, 50, 100, 2);
        spawnNaturalElements.SpawnNaturalElement(140, 110, 60, 300, 75, 30, 3);
        spawnNaturalElements.SpawnNaturalElementMineral();
        spawnWorkers.SpawnWorker(-9, 17, 50, 10);
        if (buildingManager == null)
        {
            buildingManager = FindObjectOfType<BuildingManager>();
        }
        preview = FindObjectOfType<Preview>();
        if (preview == null)
        {
            Debug.LogError("Preview not found in the scene.");
        }
    }

    public void Initialize(string infoButton)
    {
        buildingChoose= infoButton;
    }
    
    private void Update()
    {
        // foreach (var building in buildingManager.buildings)
        // {
        //     buildingManager.LvlUpCheck(building);
        // }
        
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            mouseRightDownPosition = Input.mousePosition;
            rightMousePressed = true;
        }
        if (Input.GetKeyUp(KeyCode.Mouse1) && rightMousePressed)
        {
            float distance = Vector3.Distance(mouseRightDownPosition, Input.mousePosition);
            if (distance < deplacementRightMouse)
            {
                buildingChoose = "souris";
                editMod = false;
                editNaturalElementMode = false;
                lvlUPMod = false;
                selectedBuildingData = null;
                selectedNaturalElementData = null;
                buildingManager.isInDeplacementMode = false;
                buildingManager.deplacementBuildingData = null;
                preview.HidePreview();
            }
            rightMousePressed = false;
        }

        if (Input.GetKeyDown("space") || buildingChoose == "marketplace")
        {
            editNaturalElementMode = false;
            selectedBuildingData = marketPlaceData;
            editMod = true;
            preview.SetPreviewSprite(marketPlaceData.screenBuilding);
            selectedNaturalElementData = null;
            // Debug.Log("🏪 Mode placement: MarketPlace");
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) || buildingChoose == "woodcutter")
        {
            editNaturalElementMode = false;
            selectedBuildingData = woodCutterData;
            editMod = true;
            preview.SetPreviewSprite(woodCutterData.screenBuilding);
            selectedNaturalElementData = null;
            // Debug.Log("🔨 Mode placement: WoodCutter");
        }
        
        

        if (Input.GetKeyDown(KeyCode.Alpha2) || buildingChoose == "stonequarry")
        {
            editNaturalElementMode = false;
            selectedBuildingData = stoneQuarryData;
            editMod = true;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
            selectedNaturalElementData = null;
            // Debug.Log("🪨 Mode placement: StoneQuarry");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha2) || buildingChoose == "wrought")
        {
            editNaturalElementMode = false;
            selectedBuildingData = forgeryData;
            editMod = true;
        }

        if (Input.GetKeyDown(KeyCode.Alpha3) || buildingChoose == "inventory")
        {
            editNaturalElementMode = false;
            selectedBuildingData = inventoryData;
            preview.SetPreviewSprite(inventoryData.screenBuilding);
            editMod = true;
            selectedNaturalElementData = null;
            // Debug.Log("📦 Mode placement: Inventory");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4) || buildingChoose == "house")
        {
            editNaturalElementMode = false;
            selectedBuildingData = houseData;
            editMod = true;
            preview.SetPreviewSprite(houseData.screenBuilding);
            selectedNaturalElementData = null;
            // Debug.Log("🏠 Mode placement: House");
        }

        if (Input.GetKeyDown(KeyCode.Alpha5) || buildingChoose == "info")
        {
            editMod = false;
            // Debug.Log("🚫 Mode Information");
        }

        if (Input.GetKeyDown(KeyCode.Alpha6) || buildingChoose == "tree")
        {
            editMod = false;
            selectedNaturalElementData = treeData;
            editNaturalElementMode = true;
            preview.SetPreviewSprite(selectedNaturalElementData.screenNaturalElement);
            selectedBuildingData = null;
            // Debug.Log("🌳 Mode placement: Tree");
        }
        if (buildingChoose == "forgery")
        {
            editNaturalElementMode = false;
            selectedBuildingData = forgeryData;
            editMod = true;
            preview.SetPreviewSprite(forgeryData.screenBuilding);
            // Debug.Log("⚒️ Mode placement: Forgery");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha7) || buildingChoose=="stone")
        {
            editMod = false;
            selectedNaturalElementData = rockData;
            editNaturalElementMode = true;
            preview.SetPreviewSprite(selectedNaturalElementData.screenNaturalElement);
            selectedBuildingData = null;
            // Debug.Log("🪨 Mode placement: Rock");
        }
        
        if (buildingChoose=="berry")
        {
            editMod = false;
            selectedNaturalElementData = berryData;
            editNaturalElementMode = true;
            preview.SetPreviewSprite(selectedNaturalElementData.screenNaturalElement);
            selectedBuildingData = null;
            // Debug.Log("🍓 Mode placement: Berry");
        }
        
        if (buildingChoose == "wheat")
        {
            editMod = false;
            selectedNaturalElementData = wheatData;
            editNaturalElementMode = true;
            preview.SetPreviewSprite(selectedNaturalElementData.screenNaturalElement);
            selectedBuildingData = null;
        }

        if (Input.GetKeyDown(KeyCode.Alpha9) || buildingChoose=="farmberry")
        {
            editNaturalElementMode = false;
            selectedBuildingData = farmBerryData;
            editMod = true;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
            selectedNaturalElementData = null;
            // Debug.Log("🍓 Mode placement: FarmBerry");
        }

        if (buildingChoose == "path")
        {
            editNaturalElementMode = false;
            selectedBuildingData = pathData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "ladder")
        {
            editNaturalElementMode = false;
            selectedBuildingData = ladderData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "water")
        {
            editNaturalElementMode = false;
            selectedBuildingData = wellData;
            editMod = true;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "forge")
        {
            editNaturalElementMode = false;
            selectedBuildingData = forgeryData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "mineralquarry")
        {
            editNaturalElementMode = false;
            selectedBuildingData = mineralQuerryData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "farm")
        {
            editNaturalElementMode = false;
            selectedBuildingData = wheatFarmData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "mill")
        {
            editNaturalElementMode = false;
            selectedBuildingData = millData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "chickencoop")
        {
            editNaturalElementMode = false;
            selectedBuildingData = chickencoopData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "cowpen")
        {
            editNaturalElementMode = false;
            selectedBuildingData = cowData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (buildingChoose == "pigpen")
        {
            editNaturalElementMode = false;
            selectedBuildingData = pigPenData;
            editMod = true;
            selectedNaturalElementData = null;
            preview.SetPreviewSprite(selectedBuildingData.screenBuilding);
        }
        
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            editMod = false;
            editNaturalElementMode = false;
            lvlUPMod = true;
            // Debug.Log("🔍 Mode vérification: Peut-on monter de niveau ?");
        }

        Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int gridPos = surfaceTilemap.WorldToCell(mousePos);

        bool needVerifRessources = (selectedBuildingData != null && selectedBuildingData.type != BuildingType.MarketPlace);
        if (editMod || editNaturalElementMode)
        {
            preview.ShowPreview();
            preview.UpdatePreview(gridPos, selectedBuildingData, selectedNaturalElementData, verifRessources:needVerifRessources);
        }
        else if (buildingManager.isInDeplacementMode)
        {
            preview.ShowPreview();
            preview.UpdatePreview(gridPos, buildingManager.deplacementBuildingData.building, selectedNaturalElementData, buildingManager.deplacementBuildingData.positions);
        }
        
        if ((editMod && Input.GetMouseButton(0) && !InputBlocker.IsPointerOverUI()) || (editNaturalElementMode && Input.GetMouseButton(0) && !InputBlocker.IsPointerOverUI()) || (lvlUPMod && Input.GetMouseButton(0)) || (buildingManager.isInDeplacementMode && Input.GetMouseButton(0) && !InputBlocker.IsPointerOverUI()))
        {
            if (editNaturalElementMode)
            {
                Debug.Log("Placement d'un élément naturel");
                _placementNaturalElements.PlaceNaturalElement(gridPos, selectedNaturalElementData, surfaceTilemap);
            }
            else if (editMod)
            {
                Debug.Log("Placement d'un bâtiment");
                buildingsPlacement.PlaceBuilding(gridPos, selectedBuildingData, inConstructionData, surfaceTilemap);
            }
            else if (lvlUPMod)
            {
                Debug.Log("Vérification de la possibilité de monter de niveau");
                // buildingManager.LvlUpCheck(gridPos);
                infoMod = false;
            }
            else if (buildingManager.isInDeplacementMode)
            {
                buildingManager.ReplaceBuilding(buildingManager.deplacementBuildingData, gridPos);
            }
        }
        else if (Input.GetMouseButtonDown(0) && !InputBlocker.IsPointerOverUI())
        {
			BuildingInstance buildingAtPosition = infoTiles.GetBuildingInstanceAtPosition(gridPos);
            
			infoBuilding.SetCurrentBuilding(buildingAtPosition);
        }
    }
}