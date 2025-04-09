using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;
using Scripts.Natural_Element;
using ScriptableObjects.Natural_Elements;
using ScriptableObjects.Workers;
using Scripts.GameTime;
using Scripts.Population;
using Random = UnityEngine.Random;


public class MapManager : MonoBehaviour
{
    public string batiment;
    public void Initialize(string name)
    {
        batiment = name;
    }

    [SerializeField] public Tilemap WaterTilemap;
    [SerializeField] public Tilemap GroundTilemap;
    [SerializeField] public Tilemap PlayerTilemap;

    private Building building;
    private Building selectedBuildingData;
    private BuildingManager buildingManager;
    private BuildingInstance buildingInstance;
    private PopulationManager populationManager;
    
    private NaturalElement selectedNaturalElementData;
    
    private bool editMod;
    private bool editNaturalElementMode;
    [SerializeField] private informationsTiles informationFromTiles;
    
    public void setEditMod(bool mod){ editMod= mod; }
    public void setEditNaturalElementMode(bool mod){ editNaturalElementMode= mod; }
    public bool getEditMod( ){return editMod;}
    public bool getEditNaturalElementMode( ){return editNaturalElementMode;}
    
    
    public GameObject buildingPrefab;
    
    [SerializeField] private Building campfireData;
    [SerializeField] private Building woodCutterData;
    [SerializeField] private Building stoneQuarryData;
    [SerializeField] private Building farmBerryData;
    [SerializeField] private Building inventoryData;
    [SerializeField] private Building houseData;
    
    private int buildingCounter = 0;
    
    public GameObject naturalElementPrefab;
    
    [SerializeField] private NaturalElement treeData;
    [SerializeField] private NaturalElement rockData;
    [SerializeField] private NaturalElement waterData;
    [SerializeField] private NaturalElement berryData;
    
    public GameObject workerPrefab;
    
    private ScriptableObjects.Workers.Worker worker;
    [SerializeField] private ScriptableObjects.Workers.Worker workerData;
    private Worker.WorkerManager workerManager;
    
    // Ressources qui seront dans le Resources Manager
    private int availableWood = 100;
    
    //Permet de créer le GO qui va contenir les buildings 
    private void Start()
    {
        populationManager = FindObjectOfType<PopulationManager>();
        workerManager = FindObjectOfType<Worker.WorkerManager>();
        buildingManager = FindObjectOfType<BuildingManager>();
        InitializeResources();
        InitializeWorkers();
        PlaceCampfire();
        PlaceInitialHouses();
        SpawnInitialWorkers(2);
        SpawnBushes(10);
        SpawnTrees(10);
    }
    
    private void InitializeResources()
    {
        if (buildingManager == null)
        {
            buildingManager = gameObject.AddComponent<BuildingManager>();
        }
        buildingManager.StartGeneratingResources();
    }
    
    //Premièrement récupére une touche du clavier pour choisir le type de bâtiment à placer
    // Ensuite lorsque l'utilisateur clique sur la map, on récupère la position de la souris et on place le bâtiment

    //informationFromTiles.displayRessources(ressourceManager.getTotalWood(), ressourceManager.getTotalStone(), ressourceManager.getTotalWoodStorage(), ressourceManager.getTotalStoneStore());
    void InitializeWorkers()
    {
        if (workerManager == null)
        {
            workerManager = gameObject.AddComponent<Worker.WorkerManager>();
        }
    }
    
    private void PlaceCampfire()
    {
        Vector3Int campfirePosition = new Vector3Int(0, 0, 0);
        PlaceBuilding(campfirePosition, campfireData);
    }
    
    void PlaceInitialHouses()
    {
        int numberOfHouses = 2;
        Vector3Int[] initialHousePositions = new Vector3Int[numberOfHouses];

        for (int i = 0; i < numberOfHouses; i++)
        {
            int randomX = Random.Range(-10, 10);
            int randomY = Random.Range(-10, 10);
            initialHousePositions[i] = new Vector3Int(randomX, randomY, 0);
        }

        foreach (var position in initialHousePositions)
        {
            PlaceBuilding(position, houseData);
        }
    }
    
    private void SpawnInitialWorkers(int numberOfWorkers)
    {
        for (int i = 0; i < numberOfWorkers; i++)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), 0);
            GameObject newWorker = Instantiate(workerPrefab, randomPosition, Quaternion.identity);
            WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();

            newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{workerManager.workers.Count}";

            if (instance != null)
            {
                instance.Init(workerData, Vector3Int.zero, null);
                workerManager.AddWorker(instance);

                foreach (var buildingInstance in buildingManager.buildings)
                {
                    if (buildingInstance.building.Type == BuildingType.House &&
                        buildingInstance.currentPopulation < buildingInstance.maxPopulation)
                    {
                        buildingInstance.currentPopulation++;
                        buildingInstance.houseWorkers.Add(instance);
                        instance.assignedHouse = buildingInstance;
                        break;
                    }
                }
            }
        }
    }
    
    private void SpawnBushes(int numberOfBushes)
    {
        for (int i = 0; i < numberOfBushes; i++)
        {
            int randomX = Random.Range(-10, 10);
            int randomY = Random.Range(-10, 10);
            Vector3Int bushPosition = new Vector3Int(randomX, randomY, 0);
            PlaceNaturalElement(bushPosition, berryData);
        }
    }
    
    private void SpawnTrees(int numberOfTrees)
    {
        for (int i = 0; i < numberOfTrees; i++)
        {
            int randomX = Random.Range(-10, 10);
            int randomY = Random.Range(-10, 10);
            Vector3Int treePosition = new Vector3Int(randomX, randomY, 0);
            PlaceNaturalElement(treePosition, treeData);
        }
    }
    
    private void Update()
    {
    //Premièrement récupére une touche du clavier pour choisir le type de bâtiment à placer
    // Ensuite lorsque l'utilisateur clique sur la map, on récupère la position de la souris et on place le bâtiment
    
        if (Input.GetKeyDown(KeyCode.Alpha0) || batiment=="fireCamp")
        {
            editNaturalElementMode = false;
            selectedBuildingData = campfireData;
            editMod = true;
            Debug.Log("🔥 Mode placement: Campfire");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha1) || batiment=="woodCutter")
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

        if (Input.GetKeyDown(KeyCode.Alpha2) || batiment=="stoneQuarry")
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

        if (Input.GetKeyDown(KeyCode.Alpha3) || batiment=="inventory")
        {
            editNaturalElementMode = false;
            inventoryData.totalWood = 0;
            inventoryData.totalStone = 0;
            inventoryData.maxStorage = 1000;
            inventoryData.workerInventory = 0;
            inventoryData.workerInventoryRequired = 1;
            inventoryData.productionWorkerArrived = false;
            selectedBuildingData = inventoryData;
            editMod = true;
            Debug.Log("📦 Mode placement: Inventory");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4) || batiment=="house")
        {
            editNaturalElementMode = false;
            houseData.currentPopulation = 0;
            houseData.maxPopulation = 4;
            houseData.currentPopulation = houseData.maxPopulation;
            selectedBuildingData = houseData;
            editMod = true;
            Debug.Log("🏠 Mode placement: House");
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            editMod = false;
            Debug.Log("🚫 Mode Information");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha6) || batiment=="tree" )
        {
            editMod = false;
            selectedNaturalElementData = treeData;
            editNaturalElementMode = true;
            Debug.Log("🌳 Mode placement: Tree");
        }

        if (Input.GetKeyDown(KeyCode.Alpha7) || batiment=="berryBush")
        {
            editMod = false;
            selectedNaturalElementData = berryData;
            editNaturalElementMode = true;
            Debug.Log("🍓 Mode placement: BerryBush");
        }

        if (Input.GetKeyDown(KeyCode.Alpha8) || batiment=="water")
        {
            editMod = false;
            selectedNaturalElementData = waterData;
            editNaturalElementMode = true;
            Debug.Log("💧 Mode placement: Water");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha9)||batiment=="farmBerry")
        {
            editNaturalElementMode = false;
            selectedBuildingData = farmBerryData;
            editMod = true;
            Debug.Log("🍓 Mode placement: FarmBerry");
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
                string type = GetType(GroundTilemap, mousePos);
                Debug.Log(type);
            }
        }

        if ((editMod && Input.GetMouseButtonDown(0)) || (editNaturalElementMode && Input.GetMouseButtonDown(0)))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = GroundTilemap.WorldToCell(mousePos);

            if (editNaturalElementMode)
            {
                PlaceNaturalElement(gridPos, selectedNaturalElementData);
            }
            else if (editMod)
            {
                editMod = false;
                PlaceBuilding(gridPos, selectedBuildingData);
                editMod = false;
                batiment="null";
            }
        }
    }
    
    private string GetType(Tilemap tilemap, Vector2 mousePos)
    {
        Vector3Int gridPos = tilemap.WorldToCell(mousePos);
        TileBase tile = tilemap.GetTile(gridPos);
        return GetTypeFromSprite(tile.name);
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
        
        // Check if the required resources are available
        // if (!HasRequiredResources(buildingData))
        // {
        //     Debug.LogError("❌ Pas assez de ressources pour placer ce bâtiment !");
        //     return;
        // }
        
        // int totalCurrentPopulation = populationManager.CheckPopulation();
        // int requiredWorkers = GetRequiredWorkersForBuildingType(buildingData);
        // if (totalCurrentPopulation < requiredWorkers)
        // {
        //     Debug.LogError("❌ Pas assez de population pour placer ce bâtiment !");
        //     return;
        // }
        
        GroundTilemap.SetTile(gridPosition, null);

        Vector3 worldPosition = GroundTilemap != null ? GroundTilemap.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y, 0);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

        newBuilding.name = $"{GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        if (instance != null)
        {
            instance.Init(buildingData, gridPosition);
            Debug.Log($"Building placed at grid position: {gridPosition}, world position: {worldPosition}");
            if (buildingData.Type != BuildingType.House && buildingData.Type != BuildingType.Campfire)
            {
                int requiredWorkersForBuildingType = GetRequiredWorkersForBuildingType(buildingData);
                AssignWorkersToBuilding(instance, requiredWorkersForBuildingType);
            }
            buildingManager.AddBuilding(instance);
            InitializeResources();
            
            // Pour déduire les ressources nécessaires
            // DeductResources(buildingData);

            // Update the Tilemap with the new TileBase
            switch (buildingData.Type)
            {
                case BuildingType.Campfire:
                    if (buildingData.campfireSprite != null && buildingData.campfireSprite.Length > 0)
                    {
                        GroundTilemap.SetTile(gridPosition, buildingData.campfireSprite[0]);
                    }
                    break;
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
                case BuildingType.FarmBerry:
                    if (buildingData.berryFarmSprite != null && buildingData.berryFarmSprite.Length > 0)
                    {
                        GroundTilemap.SetTile(gridPosition, buildingData.berryFarmSprite[0]);
                    }
                    break;
            }
            
            // Start construction process
            // StartCoroutine(CompleteBuildingConstruction(instance));
            
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
    }

    // private void SpawnWorkers(Building buildingdata, Vector3Int gridPosition, BuildingInstance buildingInstance)
    // {
    //     Debug.Log("👷 Spawning workers...");
    //
    //     Vector2 worldPosition =
    //         grid != null ? grid.CellToWorld(gridPosition) : new Vector3Int(gridPosition.x, gridPosition.y);
    //
    //     for (int i = 0; i < buildingdata.currentPopulation; i++)
    //     {
    //         GameObject newWorker = Instantiate(workerPrefab, worldPosition, Quaternion.identity);
    //         WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();
    //
    //         newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{buildingCounter++}";
    //
    //         if (instance != null)
    //         {
    //             instance.Init(workerData, gridPosition, buildingInstance);
    //             workerManager.AddWorker(instance);
    //             buildingInstance.houseWorkers.Add(instance);
    //         }
    //     }
    // }
    
    private void AssignWorkersToBuilding(BuildingInstance buildingInstance, int requiredWorkers)
    {
        int assignedWorkers = 0;

        foreach (var worker in workerManager.workers)
        {
            // if (worker.workerType == workerType && worker.assignedBuilding == null)
            if (worker.assignedBuilding == null)
            {
                worker.job = buildingInstance;
                worker.assignedBuilding = worker.job;
                worker.targetPosition = buildingInstance.position;
                buildingInstance.assignedWorkers.Add(worker);
                assignedWorkers++;
                worker.assignedHouse.currentPopulation -= 1;
                if (assignedWorkers >= requiredWorkers)
                {
                    break;
                }
            }
        }
        if (assignedWorkers < requiredWorkers)
        {
            Debug.LogWarning($"❌ Not enough available workers to assign to the building. Assigned {assignedWorkers} out of {requiredWorkers}.");
        }
    }

    // private void AddPopulationToHouse(int currentPopulation, int requiredWorkers)
    // {
    //     int populationToAdd = requiredWorkers - currentPopulation;
    //     
    //     foreach (var building in buildingManager.buildings)
    //     {
    //         if (building.building.Type == BuildingType.House)
    //         {
    //             if (populationToAdd > 0 && building.populationWorkerHouse < building.maxPopulation)
    //             {
    //                 building.population += populationToAdd;
    //                 populationToAdd = 0;
    //             }
    //             else if (populationToAdd == 0)
    //             {
    //                 break;
    //             }
    //         }
    //     }
    // }
    
    private IEnumerator CompleteBuildingConstruction(BuildingInstance instance)
    {
        yield return new WaitForSeconds(5f);
        instance.isUnderConstruction = false;
    }
    
    private bool HasRequiredResources(Building buildingData)
    {
        switch (buildingData.Type)
        {
            case BuildingType.WoodCutter:
                return availableWood >= buildingData.requiredWoodWoodCutter;
            case BuildingType.House:
                return availableWood >= buildingData.requiredWoodHouse;
            default:
                return true;
        }
    }
    
    private string GetBuildingIcon(string buildingName)
    {
        switch (buildingName)
        {
            case "Campfire":
                return "🔥 ";
            case "WoodCutter":
                return "🔨 ";
            case "StoneQuarry":
                return "🪨 ";
            case "Inventory":
                return "📦 ";
            case "House":
                return "🏠 ";
            case "FarmBerry":
                return "🍓 ";
            default:
                return string.Empty;
        }
    }
    
    private string GetWorkerIcon(string workerName)
    {
        switch (workerName)
        {
            case "Worker":
                return "👷 ";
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
            case "BerryBush":
                return "🍓 ";
            default:
                return string.Empty;
        }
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
                return 1; // Adjust based on your requirements
            case BuildingType.House:
                return 0; // Houses do not require workers
            default:
                return 0;
        }
    }
    
    // public int GetRequiredWoodForBuildingType(Building buildingData)
    // {
    //     switch (buildingData.Type)
    //     {
    //         case BuildingType.WoodCutter:
    //             return buildingData.requiredWoodWoodCutter;
    //         case BuildingType.House:
    //             return buildingData.requiredWoodHouse;
    //         default:
    //             return 0;
    //     }
    // }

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

        newElement.name = $"{GetElementIcon(elementData.Type.ToString())}{elementData.Type}_{buildingCounter++}";

        NaturalElementInstance instance = newElement.GetComponent<NaturalElementInstance>();
        if (instance != null)
        {
            if (elementData.Type == NaturalElementType.Tree)
            {
                int randomValue = Random.Range(1, 101);
                if (randomValue <= 60)
                {
                    elementData.woodYield = 1; // 60% chance to yield 1 wood
                }
                else if(randomValue <= 90)
                {
                    elementData.woodYield = 2; // 30% chance to yield 2 wood
                }
                else
                {
                    elementData.woodYield = 3; // 10% chance to yield 3 wood
                }
            }
            
            if (elementData.Type == NaturalElementType.BerryBush)
            {
                int randomValue = Random.Range(1, 101);
                if (randomValue <= 60)
                {
                    elementData.berryYield = 1; // 60% chance to yield 1 berry
                }
                else if(randomValue <= 90)
                {
                    elementData.berryYield = 2; // 30% chance to yield 2 berry
                }
                else
                {
                    elementData.berryYield = 3; // 10% chance to yield 3 berry
                }
            }
            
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
                
                case NaturalElementType.BerryBush:
                    if (elementData.berrySprite != null && elementData.berrySprite.Length > 0)
                    {
                        GroundTilemap.SetTile(gridPosition, elementData.berrySprite[0]);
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