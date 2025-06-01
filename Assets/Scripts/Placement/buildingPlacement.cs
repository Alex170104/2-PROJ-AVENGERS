using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.GameTime;
using Scripts.PRODUCTION_Buildings;
using TMPro;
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
    [SerializeField] private SFXManager _sfxManager;
    [SerializeField] private GameTimeManager _gameTimeManager;
    [SerializeField] private WorkerJob workerJob;
    [SerializeField] private gestionPopUpLevelUP popUp;
    [SerializeField] private WorkerManager workerManager;
    private BuildBuilding buildBuilding;
    [SerializeField] private Tilemap surfaceBelow;
    [SerializeField] private Tilemap surface;
    [SerializeField] private Tilemap surfaceTop;
    [SerializeField] private Tilemap surfaceTop2;
    [SerializeField] private Tilemap grotte;
    [SerializeField] private Tilemap walkable;
    [SerializeField] private Tilemap ground;
    [SerializeField] private Tilemap falaise;
    
    [SerializeField] private BoxCollider2D[] islandColliders;
    private NaturalElementManager naturalElementManager;
    private Advancement advancement;
    
    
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
    private PathPlacer PathPlacer;
    private LadderPlacer LadderPlacer;
    private WheatFarmPlacer WheatFarmPlacer;
    
    private int buildingCounter = 0;
    
    private Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>> buildingTypeActions;
    private Dictionary<BuildingType, Func<RessourceManager, GameObject[]>> buildingListByType;
    
    public Sprite[] constructionSprites; 

    
    private void Start()
    {
        workerJob = FindObjectOfType<WorkerJob>();
        infoTiles = FindObjectOfType<infoTiles>();
        buildBuilding = FindObjectOfType<BuildBuilding>();
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        advancement = FindObjectOfType<Advancement>();
        if (workerJob == null)
        {
            Debug.LogError("WorkerJob not found in the scene.");
        }
        if (infoTiles == null)
        {
            Debug.LogError("infoTiles not found in the scene.");
        }
        if (advancement == null)
        {
            Debug.LogError("Advancement not found in the scene.");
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

        wellPlacer = new WellPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        forgeryPlacer = new ForgeryPlacer(surface, surfaceBelow, surfaceTop, surfaceTop2);
        inConstructionPlacer = new inConstructionPlacer(surfaceBelow, surface, surfaceTop);
        mineralQuerryPlacer = new MineralQuerryPlacer(surfaceBelow, surface, surfaceTop);
        windMillPlacer = new WindMillPlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        HenHousePlacer = new HenHousePlacer(surfaceBelow, surface, surfaceTop, surfaceTop2);
        CowPenPlacer = new CowPenPlacer(surfaceBelow, surface, surfaceTop);
        PigPenPlacer = new PigPenPlacer(surfaceBelow, surface, surfaceTop);
        PathPlacer = new PathPlacer(surface, surfaceBelow);
        LadderPlacer = new LadderPlacer(surface, grotte, walkable);
        WheatFarmPlacer = new WheatFarmPlacer(surfaceBelow, surface, surfaceTop);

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
                BuildingType.Well,
                (grid, gridPosition, buildingData) =>
                {
                    wellPlacer.PlaceWell(gridPosition, buildingData.wellSprite);
     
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
                BuildingType.InConstruction,
                (grid, gridPosition, buildingData) =>
                {
                    inConstructionPlacer.PlaceInConstruction(gridPosition, buildingData.inConstructionSprite);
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
            },
            {
                BuildingType.Ladder,
                (grid, gridPosition, buildingData) =>
                {
                    LadderPlacer.PlaceLadder(gridPosition, buildingData.ladderSprite);
            
                }
            },
            {
                BuildingType.Path,
                (grid, gridPosition, buildingData) =>
                {
                    PathPlacer.PlacePath(gridPosition, buildingData.pathSprite);
                   
                }
            },
            {
                BuildingType.WheatFarm,
                (grid, gridPosition, buildingData) =>
                {
                    WheatFarmPlacer.PlaceWheatFarm(gridPosition, buildingData.wheatFarmSprite);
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
            { BuildingType.PigPen, rm => rm.pigPensList },
            { BuildingType.Path, rm => rm.pathsList },
            { BuildingType.Ladder, rm => rm.laddersList },
            { BuildingType.Well, rm => rm.wellList },
            { BuildingType.WheatFarm, rm => rm.wheatFarmsList },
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
            if (buildingData.type != BuildingType.Path)
            {
                _sfxManager.PlayPlaceBuildingSFX();
            }
            action.Invoke(grid, gridPosition, buildingData);
        }
        else
        {
            Debug.LogError($"Building type '{buildingData.type}' is not supported!");
        }
    }
    
    
        // Fonction principale
        private void PlacePath(Vector3Int gridPosition, Building buildingData, Tilemap grid)
        {
            Vector2 worldPosition = grid.CellToWorld(gridPosition);
            GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);
            newBuilding.name = $"{buildingData.name}_{buildingCounter++}";
            BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
            instance.Init(buildingData, gridPosition);
            instance.isUnderConstruction = false;
            buildingManager.AddBuilding(instance);

            // Ajout à la liste du RessourceManager
            AddBuildingToRessourceManager(ref _ressourceManager.pathsList, newBuilding);

            addGameObject(buildingData, grid, gridPosition);
            addTilemap(buildingData, grid, gridPosition, instance);
        }
        
        // Ajoute cette méthode dans buildingPlacement.cs
        private int GetAvailableWorkersCount()
        {
            if (workerManager == null) return 0;
            return workerManager.workers.Count(w => !w.isDead && w.job == null);
        }

        // Modifie la fonction principale :
        public void PlaceBuilding(Vector3Int gridPosition, Building buildingData, Building inConstructionData, Tilemap grid)
        {
            // Dans PlaceBuilding, juste au début de la méthode
            if (_gameTimeManager.hours < _gameTimeManager.dayBegin || _gameTimeManager.hours >= _gameTimeManager.dayEnd)
            {
                if (popUp != null)
                {
                    popUp.OpenPopUp();
                    popUp.setText("Vous ne pouvez pas construire la nuit !");
                    StartCoroutine(ClosePopUpAfterDelay());
                }
                return;
            }

            BuildingType[] allowedTypes = {
                BuildingType.MarketPlace,
                BuildingType.Ladder,
                BuildingType.Path,
                BuildingType.InConstruction,
                BuildingType.House
            };
            
            if (!allowedTypes.Contains(buildingData.type))
            {   
                Debug.Log(GetAvailableWorkersCount());
                if (GetAvailableWorkersCount() <= 4)
                {
                    if (popUp != null)
                    {
                        popUp.OpenPopUp();
                        popUp.setText("Pas assez de travailleurs disponibles pour construire ce bâtiment !");
                        StartCoroutine(ClosePopUpAfterDelay());
                    }
                    return;
                }
            }
            
            if (!IsPrefabAssigned()) return;
            
            if (!IsPlacementValid(gridPosition, buildingData))
                return;
            
            if (buildingData.type == BuildingType.Ladder && !IsLadderPlacementValid(gridPosition, ground, falaise))
                return;

            if (buildingData.type == BuildingType.MarketPlace)
            {
                if (_ressourceManager.marketPlace.Length != 1)
                {
                    RemoveNaturalElements(gridPosition, buildingData);
                    PlaceMarketPlace(gridPosition, buildingData, grid);
                }
                else
                { 
                    if (popUp != null)
                    {
                        popUp.OpenPopUp();
                        popUp.setText("Il ne peut y avoir qu'une place d'echange !");
                        StartCoroutine(ClosePopUpAfterDelay());
                    }
                }
                return;
            }
            PlaceOtherBuilding(gridPosition, buildingData, inConstructionData, grid);
        }
        private IEnumerator ClosePopUpAfterDelay()
        {
            yield return new WaitForSeconds(5f);
            if (popUp != null)
                popUp.ClosePopUp();
        }

    // Vérifie que le prefab est assigné
    private bool IsPrefabAssigned()
    {
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return false;
        }
        return true;
    }

    // Validation de la zone de placement
    public bool IsPlacementValid(Vector3Int gridPosition, Building buildingData, List<Vector3Int> listPosNoVerif = null)
    {
        if (!advancement.isFirstBridgeBuildCompleted() && GetNumberIsland(gridPosition) == 2 ||
            !advancement.isSecondBridgeBuildCompleted() && GetNumberIsland(gridPosition) == 3)
        {
            return false;
        }
        
        if (buildingData.type == BuildingType.Ladder)
            return true;

        for (int i = 0; i < buildingData.height; i++)
        {
            for (int j = 0; j < buildingData.width; j++)
            {
                Vector3Int pos = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                if (!infoTiles.AvailableZone(pos, false, listPosNoVerif))
                {
                    Debug.Log("Le bâtiment ne peut pas être placé ici, la zone n'est pas disponible !");
                    return false;
                }
            }
        }
        return true;
    }

    // Supprime les éléments naturels sur la zone
    public void RemoveNaturalElements(Vector3Int gridPosition, Building buildingData)
    {
        if (buildingData.type == BuildingType.Ladder)
            return;

        for (int i = 0; i < buildingData.height; i++)
        {
            for (int j = 0; j < buildingData.width; j++)
            {
                Vector3Int pos = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                NaturalElementInstance naturalElementInstance = infoTiles.GetNaturalElementAtPosition(pos);
                if (naturalElementInstance != null)
                    naturalElementInstance.DestroyNaturalElement(pos, naturalElementInstance.naturalElement);
            }
        }
    }

    // Validation spécifique pour l'échelle
    public static bool IsLadderPlacementValid(Vector3Int gridPosition, Tilemap ground, Tilemap falaise)
    {
        if (ground.GetTile(gridPosition) is null || ground.GetTile(gridPosition).name != "grass_2"
            || falaise.GetTile(gridPosition + Vector3Int.up * 1) is null || falaise.GetTile(gridPosition + Vector3Int.up * 1).name != "falaise11"
            || falaise.GetTile(gridPosition + Vector3Int.up * 2) is null || ground.GetTile(gridPosition + Vector3Int.up * 2).name != "grass_2")
        {
            Debug.Log("L'échelle ne peut pas être placée ici, la zone n'est pas disponible !");
            return false;
        }
        return true;
    }

    // Placement du MarketPlace
    private void PlaceMarketPlace(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        Vector2 worldPosition = grid.CellToWorld(gridPosition);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);
        newBuilding.name = $"{buildingData.name}_{buildingCounter++}";
        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        instance.Init(buildingData, gridPosition);
        instance.isUnderConstruction = false;
        
        IJobBehaviour job = JobFactory.AttachJobBehaviourToBuilding(instance);
        
        buildingManager.AddBuilding(instance);
        instance.InventoryStorage[ResourceType.Wood] = 500000;
        instance.InventoryStorage[ResourceType.Stone] = 500000;
        instance.InventoryStorage[ResourceType.Berry] = 100000;
        instance.InventoryStorage[ResourceType.Iron] = 500000;
        instance.InventoryStorage[ResourceType.Wheat] = 5000;
        instance.InventoryStorage[ResourceType.Milk] = 1000;
        instance.InventoryStorage[ResourceType.Egg] = 1000;
        instance.InventoryStorage[ResourceType.Baccon] = 1000;
        
        AddBuildingToRessourceManager(ref _ressourceManager.marketPlace, newBuilding);
        
        addGameObject(buildingData, grid, gridPosition);
        addTilemap(buildingData, grid, gridPosition, instance);
    }

    //Placement Ladder
    private void PlaceLadder(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        Vector2 worldPosition = grid.CellToWorld(gridPosition);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);
        newBuilding.name = $"{buildingData.name}_{buildingCounter++}";
        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        instance.Init(buildingData, gridPosition);
        instance.isUnderConstruction = false;
        buildingManager.AddBuilding(instance);

        AddBuildingToRessourceManager(ref _ressourceManager.laddersList, newBuilding);

        addGameObject(buildingData, grid, gridPosition);
        addTilemap(buildingData, grid, gridPosition, instance);
    }
    
    // Placement des autres bâtiments (hors MarketPlace)
    private void PlaceOtherBuilding(Vector3Int gridPosition, Building buildingData, Building inConstructionData, Tilemap grid)
    {
        if (buildingData.type == BuildingType.Forgery && _ressourceManager.forgesList.Length >= 1)
        {
            popUp.OpenPopUp();
            popUp.setText("Il ne peut y avoir qu'une seule forge !");
            StartCoroutine(ClosePopUpAfterDelay());
            return;
        }

        if (buildingData.type == BuildingType.Inventory && _ressourceManager.inventoriesList.Length >= 4)
        {
            popUp.OpenPopUp();
            popUp.setText("Il ne peut y avoir que 4 entrepôts !");
            StartCoroutine(ClosePopUpAfterDelay());
            return;
        }

        if (buildingData.type == BuildingType.Ladder || buildingData.type == BuildingType.Path)
        {
            var marketPlace = buildingManager.buildings.FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
            if (marketPlace != null)
            {
                bool hasResources = true;
                foreach (var resource in buildingData.ResourcesRequiredForConstruction)
                {
                    if (!marketPlace.InventoryStorage.ContainsKey(resource.Key) || marketPlace.InventoryStorage[resource.Key] < resource.Value)
                    {
                        hasResources = false;
                        break;
                    }
                }
                if (!hasResources)
                {
                    NotEnoughResources(buildingData);
                    return;
                }
                RemoveNaturalElements(gridPosition, buildingData);
                foreach (var resource in buildingData.ResourcesRequiredForConstruction)
                {
                    marketPlace.InventoryStorage[resource.Key] -= resource.Value;
                }
            }
            else
            {
                Debug.LogError("Aucun MarketPlace trouvé pour fournir les ressources.");
                return;
            }
            
            if (buildingData.type == BuildingType.Ladder)
            {
                PlaceLadder(gridPosition, buildingData, grid);    
            }
            else
            {
                PlacePath(gridPosition, buildingData, grid);    
            }
        }
        else
        {
            Vector2 worldPosition = grid.CellToWorld(gridPosition);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);
        newBuilding.name = $"{inConstructionData.name}_{buildingCounter++}";
        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        
        if (instance != null)
        {
            instance.Init(inConstructionData, gridPosition);
            
            instance.isUnderConstruction = true;

            if (HasEnoughResources(buildingData))
            {
                AddResourcesToBuilding(buildingData, instance);
                RemoveNaturalElements(gridPosition, buildingData);
                buildingManager.AddBuilding(instance);
                addGameObject(inConstructionData, grid, gridPosition);
                addTilemap(inConstructionData, grid, gridPosition, instance);
                
                if (buildingData.type == BuildingType.MarketPlace ||
                   buildingData.type == BuildingType.Path ||
                   buildingData.type == BuildingType.Ladder)
                {
                    // FinishConstruction(instance, buildingData, grid, gridPosition);
                    return;
                }

                GameObject progressGO = new GameObject("ConstructionUI");
                progressGO.transform.SetParent(newBuilding.transform);
                progressGO.transform.localPosition = new Vector3(2.5f, 6f, 0);
                progressGO.transform.localScale = Vector3.one * 35f;
                SpriteRenderer renderer = progressGO.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 100;
                renderer.sortingLayerName = "ShadowCloud";
                renderer.color = Color.white;
                Debug.DrawLine(progressGO.transform.position, progressGO.transform.position + Vector3.up, Color.red, 5f);
                
                StartCoroutine(HandleConstruction(instance, buildingData, grid, gridPosition, newBuilding, renderer));
            }
            else
            {
                NotEnoughResources(buildingData);
                Destroy(newBuilding);
            }
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
        }
    }
    
    private bool AddResourcesToBuilding(Building buildingData, BuildingInstance instance)
    {
        var marketPlace = buildingManager.buildings.FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
        if (marketPlace != null)
        {
            // Transférez les ressources du MarketPlace vers le bâtiment en construction
            foreach (var resource in buildingData.ResourcesRequiredForConstruction)
            {
                ResourceType resourceType = resource.Key;
                int requiredAmount = resource.Value;
    
                marketPlace.InventoryStorage[resourceType] -= requiredAmount;
                instance.InventoryStorage[resourceType] += requiredAmount;
            }
            return true;
        }
        else
        {
            Debug.LogError("Aucun MarketPlace trouvé pour fournir les ressources.");
            return false;
        }
    }

    public bool HasEnoughResources(Building buildingData)
    {
        var marketPlace = buildingManager.buildings.FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
        if (marketPlace != null)
        {
            foreach (var resource in buildingData.ResourcesRequiredForConstruction)
            {
                ResourceType resourceType = resource.Key;
                int requiredAmount = resource.Value;
    
                if (!marketPlace.InventoryStorage.ContainsKey(resourceType) || marketPlace.InventoryStorage[resourceType] < requiredAmount)
                {
                    return false;
                }
            }
            return true;
        }
        else
        {
            Debug.LogError("Aucun MarketPlace trouvé pour fournir les ressources.");
            return false;
        }
    }
    
        
    private IEnumerator HandleConstruction(BuildingInstance instance, Building buildingData, Tilemap grid, Vector3Int gridPosition, GameObject tempBuilding, SpriteRenderer renderer)
{
    float duration = 1f;
    float interval = duration / (constructionSprites.Length - 1);
    float timer = 0f;
    int spriteIndex = 0;

    while (timer < duration)
    {
        if (_gameTimeManager.hours >= _gameTimeManager.dayBegin && _gameTimeManager.hours < _gameTimeManager.dayEnd)
        {
            timer += Time.deltaTime;
            int newIndex = Mathf.Min((int)(timer / interval), constructionSprites.Length - 1);
            if (newIndex != spriteIndex)
            {
                spriteIndex = newIndex;
                renderer.sprite = constructionSprites[spriteIndex];
            }
        }

        yield return null;
    }

    // Attendre que le jour revienne si c'est la nuit
    while (_gameTimeManager.hours < _gameTimeManager.dayBegin || _gameTimeManager.hours >= _gameTimeManager.dayEnd)
    {
        yield return new WaitForSeconds(1f);
    }

    buildingManager.DestroyBuilding(instance);
    Destroy(tempBuilding);

    GameObject finalBuilding = Instantiate(buildingPrefab, grid.CellToWorld(gridPosition), Quaternion.identity);
    finalBuilding.name = $"{buildingData.name}_{buildingCounter++}";

    BuildingInstance finalInstance = finalBuilding.GetComponent<BuildingInstance>();
    if (finalInstance != null)
    {
        finalInstance.Init(buildingData, gridPosition);
        finalInstance.isUnderConstruction = false;

        IJobBehaviour job = JobFactory.AttachJobBehaviourToBuilding(finalInstance);
        buildingManager.AddBuilding(finalInstance);

        if (buildingListByType.TryGetValue(buildingData.type, out var getList))
        {
            var list = getList(_ressourceManager);
            AddBuildingToRessourceManager(ref list, finalBuilding);

            switch (buildingData.type)
            {
                case BuildingType.House: _ressourceManager.housesList = list; break;
                case BuildingType.WoodCutter: _ressourceManager.woodCuttersList = list; break;
                case BuildingType.FarmBerry: _ressourceManager.berryFarmsList = list; break;
                case BuildingType.StoneQuarry: _ressourceManager.stoneQuarriesList = list; break;
                case BuildingType.Inventory: _ressourceManager.inventoriesList = list; break;
                case BuildingType.FishingHut: _ressourceManager.fisheriesList = list; break;
                case BuildingType.Forgery: _ressourceManager.forgesList = list; break;
                case BuildingType.WheatFarm: _ressourceManager.wheatFarmsList = list; break;
                case BuildingType.MineralQuerry: _ressourceManager.MineralQuarry = list; break;
                case BuildingType.WindMill: _ressourceManager.windMillsList = list; break;
                case BuildingType.HenHouse: _ressourceManager.henHousesList = list; break;
                case BuildingType.CowPen: _ressourceManager.cowPensList = list; break;
                case BuildingType.PigPen: _ressourceManager.pigPensList = list; break;
                case BuildingType.Well: _ressourceManager.wellList = list; break;
                case BuildingType.Path: _ressourceManager.pathsList = list; break;
                case BuildingType.Ladder: _ressourceManager.laddersList = list; break;
            }
        }

        if (finalInstance.building.type == BuildingType.Inventory)
        {
            buildingManager.TakeResources(finalInstance);
        }

        addGameObject(buildingData, grid, gridPosition);
        addTilemap(buildingData, grid, gridPosition, finalInstance);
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

    public void addTilemap(Building buildingData, Tilemap grid, Vector3Int gridPosition, BuildingInstance instance)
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
    
    public int GetNumberIsland(Vector3Int gridPosition)
    {
        for (int i = 0; i < islandColliders.Length; i++)
        {
            if (islandColliders[i].OverlapPoint(new Vector2(gridPosition.x, gridPosition.y)))
            {
                return i + 1; // Retourne le numéro de l'ile
            }
        }
        return 0; // Aucune île
    }
    
    private void NotEnoughResources(Building buildingData)
    {
        if (popUp != null)
        {
            popUp.OpenPopUp();
            popUp.setText($"Pas assez de ressources pour construire {buildingData.name} !");

            StartCoroutine(ClosePopUpAfterDelay());
        }
    }
}