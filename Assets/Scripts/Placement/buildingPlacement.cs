using System;
using System.Collections;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using Worker;

public class buildingPlacement : MonoBehaviour
{
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private RessourceManager _ressourceManager;
    [SerializeField] private icones _icones;
    [SerializeField] private WorkerJob workerJob;
    private BuildBuilding buildBuilding;
    [SerializeField] private Tilemap surfaceBelow;
    [SerializeField] private Tilemap surface;
    [SerializeField] private Tilemap surfaceTop;
    [SerializeField] private Tilemap surfaceTop2;
    private NaturalElementManager naturalElementManager;
    
    
    private infoTiles infoTiles;
    private MarketPlacePlacer marketPlacePlacer;
    private HousePlacer housePlacer;
    private WoodCutterPlacer woodCutterPlacer;
    private StoneQuarryPlacer stoneQuarryPlacer;
    private FarmBerryPlacer farmBerryPlacer;
    private WellPlacer wellPlacer;
    private FishingHutPlacer fishingHutPlacer;
    private ForgeryPlacer forgeryPlacer;
    private inConstructionPlacer inConstructionPlacer;
    private MineralQuerryPlacer mineralQuerryPlacer;
    private WindMillPlacer windMillPlacer;
    private HenHousePlacer HenHousePlacer;
    private CowPenPlacer CowPenPlacer;
    private PigPenPlacer PigPenPlacer;
    private InventoryPlacer inventoryPlacer;
    
    
    
    private int availableWood = 100;
    private int buildingCounter = 0;
    
    private Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>> buildingTypeActions;
    private Dictionary<BuildingType, Func<RessourceManager, GameObject[]>> buildingListByType;


    private void Start()
    {
        workerJob = FindObjectOfType<WorkerJob>();
        infoTiles = FindObjectOfType<infoTiles>();
        buildBuilding = FindObjectOfType<BuildBuilding>();
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        
        if (workerJob == null)
        {
            Debug.LogError("WorkerJob not found in the scene.");
        }
        if (infoTiles == null)
        {
            Debug.LogError("infoTiles not found in the scene.");
        }
        
        InvokeRepeating(nameof(CheckAndAssignWorkers), 0f, 1f);
    }

    private void Awake()
    {
        _ressourceManager = FindObjectOfType<RessourceManager>();
        _icones = FindObjectOfType<icones>();
        buildingManager = FindObjectOfType<BuildingManager>();

        marketPlacePlacer = new MarketPlacePlacer(surfaceBelow, surface, surfaceTop);
        housePlacer = new HousePlacer(surfaceBelow, surface, surfaceTop);
        woodCutterPlacer = new WoodCutterPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        stoneQuarryPlacer = new StoneQuarryPlacer(surfaceBelow, surface, surfaceTop);
        inventoryPlacer = new InventoryPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);

        farmBerryPlacer = new FarmBerryPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);

        wellPlacer = new WellPlacer(surfaceBelow, surface, surfaceTop);
        forgeryPlacer = new ForgeryPlacer(surface, surfaceBelow, surfaceTop, surfaceTop2);
        inConstructionPlacer = new inConstructionPlacer(surfaceBelow, surface, surfaceTop);
        mineralQuerryPlacer = new MineralQuerryPlacer(surfaceBelow, surface, surfaceTop);
        windMillPlacer = new WindMillPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        HenHousePlacer = new HenHousePlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        CowPenPlacer = new CowPenPlacer(surfaceBelow, surface, surfaceTop);
        PigPenPlacer = new PigPenPlacer(surfaceBelow, surface, surfaceTop);
        


        buildingTypeActions = new Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>>
        {
            {
                BuildingType.MarketPlace,
                (grid, gridPosition, buildingData) =>
                {
                    marketPlacePlacer.PlaceMarketPlace(gridPosition, buildingData.marketPlaceSprite);
                }
            },
            {
                BuildingType.House,
                (grid, gridPosition, buildingData) =>
                {
                    housePlacer.PlaceHouse(gridPosition, buildingData.houseSprite);
                    
                }
            },
            {
                BuildingType.WoodCutter,
                (grid, gridPosition, buildingData) =>
                {
                    woodCutterPlacer.PlaceWoodCutter(gridPosition, buildingData.woodCutterSprite);
                }
            },
            {
                BuildingType.FarmBerry,
                (grid, gridPosition, buildingData) =>
                {
                    farmBerryPlacer.PlaceFarmBerry(gridPosition, buildingData.berryFarmSprite);
                }
            },
            {
                BuildingType.StoneQuarry,
                (grid, gridPosition, buildingData) =>
                {
                    stoneQuarryPlacer.PlaceStoneQuarry(gridPosition, buildingData.stoneQuarrySprite);
                }
            },
            {
                BuildingType.Inventory,
                (grid, gridPosition, buildingData) =>
                {
                    inventoryPlacer.PlaceInventory(gridPosition, buildingData.inventorySprite);
                }
            },
            {
                BuildingType.inConstruction,(grid, gridPosition, buildingData) =>
                {
                    inConstructionPlacer.PlaceInConstruction(gridPosition, buildingData.inConstructionSprite);
                }
            },
            {
                BuildingType.FishingHut,
                (grid, gridPosition, buildingData) =>
                {
                    fishingHutPlacer.PlaceFishingHut(gridPosition, buildingData.wellSprite);
                }
            },
            {
                BuildingType.Forgery,
                (grid, gridPosition, buildingData) =>
                {
                    forgeryPlacer.PlaceForgery(gridPosition, buildingData.forgingSprite);
                }
            },
            {
                BuildingType.MineralQuerry,
                (grid, gridPosition, buildingData) =>
                {
                    mineralQuerryPlacer.PlaceMineralQuerry(gridPosition, buildingData.mineralQuarrySprite);
                }
            },
            {
                BuildingType.WindMill,
                (grid, gridPosition, buildingData) =>
                {
                    windMillPlacer.PlaceWindMill(gridPosition, buildingData.windMillSprite);
                }
            },
            {
                BuildingType.HenHouse,
                (grid, gridPosition, buildingData) =>
                {
                    HenHousePlacer.PlaceHenHouse(gridPosition, buildingData.henHouseSprite);
                }
            },
            {
                BuildingType.CowPen,
                (grid, gridPosition, buildingData) =>
                {
                    CowPenPlacer.PlaceCowPen(gridPosition, buildingData.cowPenSprite);
                }
            },
            {
                BuildingType.PigPen,
                (grid, gridPosition, buildingData) =>
                {
                    PigPenPlacer.PlacePigPen(gridPosition, buildingData.pigPenSprite);
                }
            }
        };
        
        
        buildingListByType = new Dictionary<BuildingType, Func<RessourceManager, GameObject[]>>
        {
            { BuildingType.MarketPlace, rm => rm.marketPlace },
            { BuildingType.House, rm => rm.housesList },
            { BuildingType.WoodCutter, rm => rm.woodCuttersList },
            { BuildingType.FarmBerry, rm => rm.berryFarmsList },
            { BuildingType.StoneQuarry, rm => rm.stoneQuarriesList },
            { BuildingType.Inventory, rm => rm.inventoriesList },
            { BuildingType.FishingHut, rm => rm.fisheriesList },
            { BuildingType.Forgery, rm => rm.forgesList },
            { BuildingType.MineralQuerry, rm => rm.MineralQuarry },
            { BuildingType.WindMill, rm => rm.windMillsList },
            { BuildingType.HenHouse, rm => rm.henHousesList },
            { BuildingType.CowPen, rm => rm.cowPensList },
            { BuildingType.PigPen, rm => rm.pigPensList }
        };
    }

    private void AddBuildingToRessourceManager(ref GameObject[] buildingList, GameObject buildingInstance)
    {
        Array.Resize(ref buildingList, buildingList.Length + 1);
        buildingList[^1] = buildingInstance;
    }
    
    
    private void addGameObject(Building buildingData, Tilemap grid, Vector3Int gridPosition)
    {
        if (buildingTypeActions.TryGetValue(buildingData.type, out var action))
        {
            action.Invoke(grid, gridPosition, buildingData);
        }
        else
        {
            Debug.LogError($"Building type '{buildingData.type}' is not supported!");
        }
    }
    
    
    public void PlaceBuilding(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        Debug.Log("BITEEEEEEEEEEEEEE");
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return;
        }
        
        for (int i = 0; i < buildingData.height; i++)
        {
            for (int j = 0; j < buildingData.width; j++)
            {
                Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                if (!infoTiles.AvailableZone(positionTest, false))
                {
                    Debug.LogError("Le bâtiment ne peut pas être placé ici, la zone n'est pas disponible !");
                    return;
                }
            }
        }
        for (int i = 0; i < buildingData.height; i++)
        {
            for (int j = 0; j < buildingData.width; j++)
            {
                Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                NaturalElementInstance naturalElementInstance = infoTiles.GetNaturalElementAtPosition(positionTest);
                if (naturalElementInstance != null)
                {
                    naturalElementInstance.DestroyNaturalElement(positionTest, naturalElementInstance.naturalElement);
                }
            }
        }
        
        grid.SetTile(gridPosition, null);
        Vector2 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);
        SFXManager.Instance?.PlayPlaceBuildingSFX();
        newBuilding.name = $"{_icones.GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        if (instance != null)
        {
            instance.Init(buildingData, gridPosition);
            
            if (JobRegistry.JobBehavioursByType.TryGetValue(buildingData.type, out var jobType))
            {
                if (newBuilding.GetComponent(jobType) == null)
                {
                    newBuilding.AddComponent(jobType);
                }
            }
            
            buildingManager.AddBuilding(instance);
            buildingManager.TakeResources(instance);
            if (buildingData.type == BuildingType.MarketPlace)
            {
                instance.InventoryStorage[ResourceType.Wood] = 100;
            }
            
            addGameObject(buildingData, grid, gridPosition);
            if (buildingListByType.TryGetValue(buildingData.type, out var listGetter))
            {
                var list = listGetter(_ressourceManager);
                AddBuildingToRessourceManager(ref list, newBuilding);
                // Remet à jour la référence dans le RessourceManager
                switch (buildingData.type)
                {
                    case BuildingType.MarketPlace: _ressourceManager.marketPlace = list; break;
                    case BuildingType.House: _ressourceManager.housesList = list; break;
                    case BuildingType.WoodCutter: _ressourceManager.woodCuttersList = list; break;
                    case BuildingType.FarmBerry: _ressourceManager.berryFarmsList = list; break;
                    case BuildingType.StoneQuarry: _ressourceManager.stoneQuarriesList = list; break;
                    case BuildingType.Inventory: _ressourceManager.inventoriesList = list; break;
                    case BuildingType.FishingHut: _ressourceManager.fisheriesList = list; break;
                    case BuildingType.Forgery: _ressourceManager.forgesList = list; break;
                    case BuildingType.MineralQuerry: _ressourceManager.MineralQuarry = list; break;
                    case BuildingType.WindMill: _ressourceManager.windMillsList = list; break;
                    case BuildingType.HenHouse: _ressourceManager.henHousesList = list; break;
                    case BuildingType.CowPen: _ressourceManager.cowPensList = list; break;
                    case BuildingType.PigPen: _ressourceManager.pigPensList = list; break;
                }
            }
            
           
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
    }
    
    private void CheckAndAssignWorkers()
    {
        foreach (var building in buildingManager.buildings)
        {
            if (building.building.type != BuildingType.House && building.building.type != BuildingType.Inventory && workerJob.requiredWorker(building) > 0)
            {
                int maxWorkers = workerJob.requiredWorker(building);
                if (building.assignedWorkers.Count < maxWorkers)
                {
                    workerJob.AssignWorkersToBuilding(building);
                }
            }
        }
    }   
}
