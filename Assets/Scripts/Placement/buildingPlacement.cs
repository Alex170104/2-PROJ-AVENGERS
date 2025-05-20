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
    [SerializeField] private Tilemap grotte;
    [SerializeField] private Tilemap walkable;
    [SerializeField] private Tilemap ground;
    [SerializeField] private Tilemap falaise;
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
    private PathPlacer PathPlacer;
    private LadderPlacer LadderPlacer;
    
    private int availableWood = 100;
    private int buildingCounter = 0;
    
    private Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>> buildingTypeActions;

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

        farmBerryPlacer = new FarmBerryPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);

        wellPlacer = new WellPlacer(surfaceBelow, surface, surfaceTop);
        forgeryPlacer = new ForgeryPlacer(surface, surfaceBelow, surfaceTop, surfaceTop2);
        inConstructionPlacer = new inConstructionPlacer(surfaceBelow, surface, surfaceTop);
        mineralQuerryPlacer = new MineralQuerryPlacer(surfaceBelow, surface, surfaceTop);
        windMillPlacer = new WindMillPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        HenHousePlacer = new HenHousePlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        CowPenPlacer = new CowPenPlacer(surfaceBelow, surface, surfaceTop);
        PigPenPlacer = new PigPenPlacer(surfaceBelow, surface, surfaceTop);
        PathPlacer = new PathPlacer(surface);
        LadderPlacer = new LadderPlacer(surface, grotte, walkable);

        buildingTypeActions = new Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>>
        {
            {
                BuildingType.MarketPlace,
                (grid, gridPosition, buildingData) =>
                {
                    marketPlacePlacer.PlaceMarketPlace(gridPosition, buildingData.marketPlaceSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.marketPlace, buildingPrefab);
                }
            },
            {
                BuildingType.House,
                (grid, gridPosition, buildingData) =>
                {
                    housePlacer.PlaceHouse(gridPosition, buildingData.houseSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.housesList, buildingPrefab);
                }
            },
            {
                BuildingType.WoodCutter,
                (grid, gridPosition, buildingData) =>
                {
                    woodCutterPlacer.PlaceWoodCutter(gridPosition, buildingData.woodCutterSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.woodCuttersList, buildingPrefab);
                }
            },
            {
                BuildingType.FarmBerry,
                (grid, gridPosition, buildingData) =>
                {
                    farmBerryPlacer.PlaceFarmBerry(gridPosition, buildingData.berryFarmSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.berryFarmsList, buildingPrefab);
                }
            },
            {
                BuildingType.StoneQuarry,
                (grid, gridPosition, buildingData) =>
                {
                    stoneQuarryPlacer.PlaceStoneQuarry(gridPosition, buildingData.stoneQuarrySprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.stoneQuarriesList, buildingPrefab);
                }
            },
            {
                BuildingType.Inventory,
                (grid, gridPosition, buildingData) =>
                {
                    AddTile(grid, gridPosition, buildingData.inventorySprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.inventoriesList, buildingPrefab);
                }
            },
            {
                BuildingType.FishingHut,
                (grid, gridPosition, buildingData) =>
                {
                    fishingHutPlacer.PlaceFishingHut(gridPosition, buildingData.wellSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.fisheriesList, buildingPrefab);
                }
            },
            {
                BuildingType.Forgery,
                (grid, gridPosition, buildingData) =>
                {
                    forgeryPlacer.PlaceForgery(gridPosition, buildingData.forgingSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.forgesList, buildingPrefab);
                }
            },
            {
                BuildingType.MineralQuerry,
                (grid, gridPosition, buildingData) =>
                {
                    mineralQuerryPlacer.PlaceMineralQuerry(gridPosition, buildingData.mineralQuarrySprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.MineralQuarry, buildingPrefab);
                }
            },
            {
                BuildingType.WindMill,
                (grid, gridPosition, buildingData) =>
                {
                    windMillPlacer.PlaceWindMill(gridPosition, buildingData.windMillSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.windMillsList, buildingPrefab);
                }
            },
            {
                BuildingType.HenHouse,
                (grid, gridPosition, buildingData) =>
                {
                    HenHousePlacer.PlaceHenHouse(gridPosition, buildingData.henHouseSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.henHousesList, buildingPrefab);
                }
            },
            {
                BuildingType.CowPen,
                (grid, gridPosition, buildingData) =>
                {
                    CowPenPlacer.PlaceCowPen(gridPosition, buildingData.cowPenSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.cowPensList, buildingPrefab);
                }
            },
            {
                BuildingType.PigPen,
                (grid, gridPosition, buildingData) =>
                {
                    PigPenPlacer.PlacePigPen(gridPosition, buildingData.pigPenSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.pigPensList, buildingPrefab);
                }
            },
            {
                BuildingType.Ladder,
                (grid, gridPosition, buildingData) =>
                {
                    LadderPlacer.PlaceLadder(gridPosition, buildingData.ladderSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.laddersList, buildingPrefab);
                }
            },
            {
                BuildingType.Path,
                (grid, gridPosition, buildingData) =>
                {
                    PathPlacer.PlacePath(gridPosition, buildingData.pathSprite);
                    AddBuildingToRessourceManager(ref _ressourceManager.pathsList, buildingPrefab);
                }
            }
        };
    }

    private void AddBuildingToRessourceManager(ref GameObject[] buildingList, GameObject building)
    {
         Array.Resize(ref buildingList, buildingList.Length + 1);
         buildingList[^1] = building;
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
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return;
        }

        if (buildingData.type != BuildingType.Ladder)
        {
            for (int i = 0; i < buildingData.height; i++)
            {
                for (int j = 0; j < buildingData.width; j++)
                {
                    Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                    if (!infoTiles.AvailableZone(positionTest, false))
                    {
                        Debug.Log("Le bâtiment ne peut pas être placé ici, la zone n'est pas disponible !");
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
        }

        // Si c'est une échelle, on vérifie la zone différemment
        else
        {
            if (ground.GetTile(gridPosition).name != "grass_2"
                || ground.GetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right).name != "grass_2"
                || falaise.GetTile(gridPosition + Vector3Int.up * 1).name != "falaise11"
                || falaise.GetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right).name != "falaise11"
                || falaise.GetTile(gridPosition + Vector3Int.up * 2).name != "falaise2"
                || falaise.GetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right).name != "falaise2")
            {
                Debug.Log("L'échelle ne peut pas être placée ici, la zone n'est pas disponible !");
                return;
            }
        }
        
        grid.SetTile(gridPosition, null);
        Vector2 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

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

    private void addTilemap(Building buildingData, Tilemap grid, Vector3Int gridPosition, BuildingInstance instance)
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
    
    
    private void AddTile(Tilemap grid, Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length > 0)
        {
            grid.SetTile(gridPosition, sprites[0]);
        }
    }
}
