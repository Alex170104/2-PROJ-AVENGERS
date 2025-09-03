using System;
using System.Collections;
using System.Collections.Generic;
using Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;
using ScriptableObjects.Natural_Elements;
using Scripts.PRODUCTION_Buildings;
using Worker;

public enum MapMode
{
    None,
    PlaceBuilding,
    PlaceNaturalElement,
    Upgrade
}

public class MapManager : MonoBehaviour
{
    [SerializeField] public Tilemap waterTilemap;
    [SerializeField] public Tilemap groundTilemap;
    [SerializeField] public Tilemap surfaceTilemap;
    [SerializeField] public Tilemap falaiseTilemap;
    [SerializeField] public Tilemap interditeTilemap;
    [SerializeField] public Tilemap interditeHauteur2Tilemap;

    private Building selectedBuildingData;
    private NaturalElement selectedNaturalElementData;
    private BuildingManager buildingManager;
    public infoTiles infoTiles;
    public InfoBuilding infoBuilding;
    [SerializeField] private RessourceManager ressourceManager;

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

    private MapMode currentMode = MapMode.None;

    private Dictionary<string, Building> buildingLookup;
    private Dictionary<string, NaturalElement> naturalLookup;
    private Dictionary<KeyCode, string> shortcuts;

    private void Start()
    {
        mainCamera = Camera.main;
        SetupLookups();

        spawnNaturalElements.SpawnNaturalElement(-9, 17, 50, 100, 50, 50, 2);
        spawnNaturalElements.SpawnNaturalElement(100, 17, 30, 20, 50, 100, 2);
        spawnNaturalElements.SpawnNaturalElement(140, 110, 60, 300, 75, 30, 3);
        spawnNaturalElements.SpawnNaturalElementMineral();
        StartCoroutine(SpawnWorkersWithDelay());

        if (buildingManager == null)
        {
            buildingManager = FindObjectOfType<BuildingManager>();
        }
        preview = FindObjectOfType<Preview>();
    }

    private void SetupLookups()
    {
        buildingLookup = new Dictionary<string, Building>(StringComparer.OrdinalIgnoreCase)
        {
            {"marketplace", marketPlaceData},
            {"woodcutter", woodCutterData},
            {"stonequarry", stoneQuarryData},
            {"wrought", forgeryData},
            {"inventory", inventoryData},
            {"house", houseData},
            {"forgery", forgeryData},
            {"farmberry", farmBerryData},
            {"path", pathData},
            {"ladder", ladderData},
            {"water", wellData},
            {"forge", forgeryData},
            {"mineralquarry", mineralQuerryData},
            {"farm", wheatFarmData},
            {"mill", millData},
            {"chickencoop", chickencoopData},
            {"cowpen", cowData},
            {"pigpen", pigPenData}
        };

        naturalLookup = new Dictionary<string, NaturalElement>(StringComparer.OrdinalIgnoreCase)
        {
            {"tree", treeData},
            {"stone", rockData},
            {"berry", berryData},
            {"wheat", wheatData},
            {"iron", ironData},
            {"gold", goldData},
            {"diamond", diamondData}
        };

        shortcuts = new Dictionary<KeyCode, string>
        {
            {KeyCode.Space, "marketplace"},
            {KeyCode.Alpha1, "woodcutter"},
            {KeyCode.Alpha2, "stonequarry"},
            {KeyCode.Alpha3, "inventory"},
            {KeyCode.Alpha4, "house"},
            {KeyCode.Alpha6, "tree"},
            {KeyCode.Alpha7, "stone"},
            {KeyCode.Alpha9, "farmberry"}
        };
    }

    private IEnumerator SpawnWorkersWithDelay()
    {
        yield return new WaitForSeconds(1f);
        spawnWorkers.SpawnWorker(-9, 17, 50, 10);
    }

    public void Initialize(string key)
    {
        SetModeFromKey(key);
    }

    private void SetModeFromKey(string key)
    {
        if (string.IsNullOrEmpty(key)) return;

        key = key.ToLower();

        if (buildingLookup.TryGetValue(key, out var building))
        {
            SetBuildingMode(building);
            return;
        }

        if (naturalLookup.TryGetValue(key, out var natural))
        {
            SetNaturalMode(natural);
            return;
        }

        if (key == "souris")
        {
            ResetMode();
            return;
        }

        if (key == "info")
        {
            currentMode = MapMode.None;
        }
    }

    private void SetBuildingMode(Building building)
    {
        selectedBuildingData = building;
        selectedNaturalElementData = null;
        currentMode = MapMode.PlaceBuilding;
        if (preview != null)
        {
            preview.SetPreviewSprite(building.screenBuilding);
        }
    }

    private void SetNaturalMode(NaturalElement element)
    {
        selectedNaturalElementData = element;
        selectedBuildingData = null;
        currentMode = MapMode.PlaceNaturalElement;
        if (preview != null)
        {
            preview.SetPreviewSprite(element.screenNaturalElement);
        }
    }

    private void ResetMode()
    {
        currentMode = MapMode.None;
        selectedBuildingData = null;
        selectedNaturalElementData = null;
        if (buildingManager != null)
        {
            buildingManager.isInDeplacementMode = false;
            buildingManager.deplacementBuildingData = null;
        }
        if (preview != null)
        {
            preview.HidePreview();
        }
    }

    private void Update()
    {
        foreach (var pair in shortcuts)
        {
            if (Input.GetKeyDown(pair.Key))
            {
                SetModeFromKey(pair.Value);
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            currentMode = MapMode.Upgrade;
        }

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
                ResetMode();
            }
            rightMousePressed = false;
        }

        Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int gridPos = surfaceTilemap.WorldToCell(mousePos);

        bool needVerifRessources = (selectedBuildingData != null && selectedBuildingData.type != BuildingType.MarketPlace);

        if (currentMode == MapMode.PlaceBuilding || currentMode == MapMode.PlaceNaturalElement)
        {
            if (preview != null)
            {
                preview.ShowPreview();
                preview.UpdatePreview(gridPos, selectedBuildingData, selectedNaturalElementData, verifRessources: needVerifRessources);
            }
        }
        else if (buildingManager != null && buildingManager.isInDeplacementMode)
        {
            if (preview != null)
            {
                preview.ShowPreview();
                preview.UpdatePreview(gridPos, buildingManager.deplacementBuildingData.building, null, buildingManager.deplacementBuildingData.positions);
            }
        }

        if (Input.GetMouseButton(0) && !InputBlocker.IsPointerOverUI())
        {
            switch (currentMode)
            {
                case MapMode.PlaceNaturalElement:
                    _placementNaturalElements.PlaceNaturalElement(gridPos, selectedNaturalElementData, surfaceTilemap);
                    break;
                case MapMode.PlaceBuilding:
                    buildingsPlacement.PlaceBuilding(gridPos, selectedBuildingData, inConstructionData, surfaceTilemap);
                    break;
                case MapMode.Upgrade:
                    // buildingManager.LvlUpCheck(gridPos);
                    break;
            }

            if (buildingManager != null && buildingManager.isInDeplacementMode)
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

