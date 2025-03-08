using System;
using System.Collections;
using System.Collections.Generic;
using Imports.Scripts;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;
using Imports.Scripts.Natural_Element;
using Imports.ScriptableObjects.Natural_Elements;
using Imports.ScriptableObjects.Workers;
using Random = UnityEngine.Random;


public class MapManager : MonoBehaviour
{
    [SerializeField] public Tilemap grid;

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
    
    private Worker worker;
    [SerializeField] private Worker workerData;
    private WorkerManager workerManager;
    
    // Ressources qui seront dans le Resources Manager
    private int availableWood = 100;
    
    //Permet de créer le GO qui va contenir les buildings 
    private void Start()
    {
        InitializeResources();
        InitializeWorkers();
    }
    
    private void InitializeResources()
    {
        if (buildingManager == null)
        {
            buildingManager = gameObject.AddComponent<BuildingManager>();
        }
        buildingManager.StartGeneratingResources(this);
    }
    
    private void InitializeWorkers()
    {
        if (workerManager == null)
        {
            workerManager = gameObject.AddComponent<WorkerManager>();
        }
    }

    //Premièrement récupére une touche du clavier pour choisir le type de bâtiment à placer
    // Ensuite lorsque l'utilisateur clique sur la map, on récupère la position de la souris et on place le bâtiment
    private void Update()
    {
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
        
        if ((!editMod && Input.GetMouseButtonDown(0)) || (!editNaturalElementMode && Input.GetMouseButtonDown(0)))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = grid.WorldToCell(mousePos);

            BuildingInstance buildingInstance = GetBuildingInstanceAtPosition(gridPos);
            if (buildingInstance != null)
            {
                informationFromTiles.displayInformations(buildingInstance.name,buildingInstance.building.description,buildingInstance.building.woodPerSecond,buildingInstance.stoneStorage,buildingInstance.building.Type.ToString());
            }
            else
            {
                Debug.Log("Aucun bâtiment sélectionné !");
            }
        }

        if ((editMod && Input.GetMouseButtonDown(0)) || (editNaturalElementMode && Input.GetMouseButtonDown(0)))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = grid.WorldToCell(mousePos);

            if (editNaturalElementMode)
            {
                PlaceNaturalElement(gridPos, selectedNaturalElementData);
            }
            else if (editMod)
            {
                PlaceBuilding(gridPos, selectedBuildingData);
            }
        }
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
        if (!HasRequiredResources(buildingData))
        {
            Debug.LogError("❌ Pas assez de ressources pour placer ce bâtiment !");
            return;
        }

        // Check if there is enough population to place the building
        var checkPopulation = buildingManager.CheckPopulation();
        int requiredWorkers = GetRequiredWorkersForBuildingType(buildingData);
        if (checkPopulation.currentPopulation < requiredWorkers)
        {
            // Ajoute de la population aux maisons tant qu'il y a des places disponibles
            AddPopulationToHouse(checkPopulation.currentPopulation, requiredWorkers);
            
            checkPopulation = buildingManager.CheckPopulation();
            
            if (checkPopulation.currentPopulation < requiredWorkers)
            {
                Debug.LogError("❌ Pas assez de population pour placer ce bâtiment !");
                return;
            }
        }
        
        grid.SetTile(gridPosition, null);

        Vector3 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y, 0);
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
                AssignWorkersToBuilding(instance, buildingData.Type, requiredWorkersForBuildingType);
            }
            buildingManager.AddBuilding(instance);
            InitializeResources();
            
            // Pour déduire les ressources nécessaires
            // DeductResources(buildingData);

            // Update the Tilemap with the new TileBase
            switch (buildingData.Type)
            {
                case BuildingType.WoodCutter:
                    if (buildingData.woodCutterSprite != null && buildingData.woodCutterSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.woodCutterSprite[0]);
                    }
                    break;
                case BuildingType.StoneQuarry:
                    if (buildingData.stoneQuarrySprite != null && buildingData.stoneQuarrySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.stoneQuarrySprite[0]);
                    }
                    break;
                case BuildingType.Inventory:
                    if (buildingData.inventorySprite != null && buildingData.inventorySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.inventorySprite[0]);
                    }
                    break;
                case BuildingType.House:
                    if (buildingData.houseSprite != null && buildingData.houseSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.houseSprite[0]);
                        SpawnWorkers(buildingData, gridPosition, instance);
                    }
                    break;
                
                case BuildingType.FarmBerry:
                    if (buildingData.berryFarmSprite != null && buildingData.berryFarmSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.berryFarmSprite[0]);
                    }
                    break;
            }
            
            // Start construction process
            StartCoroutine(CompleteBuildingConstruction(instance));
            
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
    }

    private void SpawnWorkers(Building buildingdata, Vector3Int gridPosition, BuildingInstance buildingInstance)
    {
        Debug.Log("👷 Spawning workers...");

        Vector2 worldPosition =
            grid != null ? grid.CellToWorld(gridPosition) : new Vector3Int(gridPosition.x, gridPosition.y);

        for (int i = 0; i < buildingdata.population; i++)
        {
            GameObject newWorker = Instantiate(workerPrefab, worldPosition, Quaternion.identity);
            WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();

            newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{buildingCounter++}";

            if (instance != null)
            {
                instance.Init(workerData, gridPosition, buildingInstance);
                workerManager.AddWorker(instance);
            }
        }
    }
    
    private void AssignWorkersToBuilding(BuildingInstance buildingInstance, BuildingType buildingType, int requiredWorkers)
    {
        WorkerType workerType = GetWorkerTypeForBuilding(buildingType);
        int assignedWorkers = 0;

        foreach (var worker in workerManager.workers)
        {
            if (worker.workerType == workerType && worker.assignedBuilding == null)
            {
                worker.assignedBuilding = buildingInstance;
                worker.targetPosition = buildingInstance.position;
                Debug.Log($"Assigning worker to building at position: {buildingInstance.position}");
                buildingInstance.assignedWorkers.Add(worker);
                assignedWorkers++;
                if (assignedWorkers >= requiredWorkers)
                {
                    break;
                }
            }
        }
        if (assignedWorkers < requiredWorkers)
        {
            Debug.LogWarning($"❌ Not enough available workers of type {workerType} to assign to the building. Assigned {assignedWorkers} out of {requiredWorkers}.");
        }
    }
    
    private WorkerType GetWorkerTypeForBuilding(BuildingType buildingType)
    {
        switch (buildingType)
        {
            case BuildingType.WoodCutter:
                return WorkerType.WoodCutter;
            case BuildingType.StoneQuarry:
                return WorkerType.StoneQuarry;
            case BuildingType.Inventory:
                return WorkerType.Inventory;
            case BuildingType.FarmBerry:
                return WorkerType.FarmBerry;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void AddPopulationToHouse(int currentPopulation, int requiredWorkers)
    {
        int populationToAdd = requiredWorkers - currentPopulation;
        
        foreach (var building in buildingManager.buildings)
        {
            if (building.building.Type == BuildingType.House)
            {
                if (populationToAdd > 0 && building.populationWorkerHouse < building.maxPopulation)
                {
                    building.population += populationToAdd;
                    populationToAdd = 0;
                }
                else if (populationToAdd == 0)
                {
                    break;
                }
            }
        }
    }
    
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
                return buildingData.workerInventoryRequired;
            case BuildingType.FarmBerry:
                return buildingData.workerFarmBerryRequired;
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

        grid.SetTile(gridPosition, null);

        Vector2 worldPosition =
            grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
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
                        grid.SetTile(gridPosition, elementData.treeSprite[0]);
                    }

                    break;
                case NaturalElementType.Rock:
                    if (elementData.rockSprite != null && elementData.rockSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.rockSprite[0]);
                    }

                    break;
                case NaturalElementType.Water:
                    if (elementData.waterSprite != null && elementData.waterSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.waterSprite[0]);
                    }

                    break;
                
                case NaturalElementType.BerryBush:
                    if (elementData.berrySprite != null && elementData.berrySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.berrySprite[0]);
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