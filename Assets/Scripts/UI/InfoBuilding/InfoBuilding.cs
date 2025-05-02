
using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using UnityEngine;
using Scripts.PRODUCTION_Buildings;
using TMPro;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class InfoBuilding : MonoBehaviour
{
    
    private BuildingInstance buildingAtPosition=null;
    
    public GameObject infoBuildingPrefab;
    private bool isPanelOpen = false;
    
    public TextMeshProUGUI nameBuilding;
    public TextMeshProUGUI levelBuilding;
    public TextMeshProUGUI descriptionBuilding;
    public TextMeshProUGUI specialInfoBuilding;
	
    public Tilemap tilemap;
    public Color highlightColor = Color.cyan;

    
    public void Start()
    {
	    infoBuildingPrefab.SetActive(isPanelOpen);
    }

    private void Update()
    {
	    if (buildingAtPosition != null && isPanelOpen)
	    {
		    InfoBuildingHUC();
	    }
	    
    }

    public void SetCurrentBuilding(BuildingInstance instance){
    	buildingAtPosition = instance;

    	if (buildingAtPosition != null)
    	{
        	Debug.Log("📦 Bâtiment sélectionné : " + buildingAtPosition.name);
        	
	        setIsOpenPanel(true);
    	}
    	else
    	{
        Debug.Log("🚫 Aucun bâtiment à cette position.");
        setIsOpenPanel(false);
    	}
	}

	public void setIsOpenPanel(bool open)
	{
		isPanelOpen = open;
		infoBuildingPrefab.SetActive(isPanelOpen);
	}
    public void InfoBuildingHUC()
    {
        nameBuilding.text = buildingAtPosition.building.name;
        levelBuilding.text=buildingAtPosition.level.ToString();
        switch (buildingAtPosition.building.type)
        {
	        case BuildingType.House:
		        descriptionBuilding.text = "Un toit, quatre murs, et l’espoir d’un lendemain meilleur. Cette habitation modeste accueille les premiers habitants de votre cité. C’est ici que naissent les rêves, les familles... et parfois les embouteillages de poussettes. Plus votre ville grandit, plus ces maisons deviennent le cœur battant de la vie quotidienne.";
		        specialInfoBuilding.text = "Population : " + buildingAtPosition.currentPopulation.ToString()+"/" + buildingAtPosition.building.maxPopulation.ToString();
				specialInfoBuilding.text += "\n\n";
				specialInfoBuilding.text += "Habitant : " ;
		        for (int i = 0; i <buildingAtPosition.currentPopulation; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
				break;
	        case BuildingType.MarketPlace:
		        descriptionBuilding.text = "Véritable carrefour de la vie urbaine, cette place bourdonne d’activité du lever au coucher du soleil. C’est ici que les travailleurs partagent un repas, que les ressources circulent, et que les potins vont plus vite que les charrettes. Entre cris de marchands et rires d’ouvriers, cette place est l’âme vivante de votre cité — un lieu où tout passe... surtout les baies.";
		        specialInfoBuilding.text = "Travailleurs : " + buildingAtPosition.assignedWorkers.Count.ToString() +"/" + buildingAtPosition.workerMarketPlaceRequired.ToString();
		        specialInfoBuilding.text += "\n\n";
				specialInfoBuilding.text += "Travailleurs : " ;
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\n\n";
		        specialInfoBuilding.text += "Bois stocké : "+ buildingAtPosition.InventoryStorage[ResourceType.Wood].ToString();
		        specialInfoBuilding.text += "\nPierre stocké : "+buildingAtPosition.InventoryStorage[ResourceType.Stone].ToString();
		        specialInfoBuilding.text += "\nBaie stocké : "+buildingAtPosition.InventoryStorage[ResourceType.Berry].ToString();
				break;
	        case BuildingType.FarmBerry:
		        descriptionBuilding.text = "Des rangées de buissons bien dodus, un parfum sucré dans l’air et des doigts tout rouges en fin de journée. La ferme à baies fournit une source de nourriture simple mais précieuse, idéale pour nourrir les travailleurs affamés. Les baies ne se contentent pas de remplir les ventres : elles remplissent aussi les paniers, les marchés… et parfois les poches des gourmands.";
		        specialInfoBuilding.text = "Travailleurs : " + buildingAtPosition.assignedWorkers.Count.ToString() +"/" + buildingAtPosition.workerFarmBerryRequired.ToString();
		        specialInfoBuilding.text += "\n\n";
		        specialInfoBuilding.text += "Travailleurs : " ;
		        specialInfoBuilding.text += "\n\n";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nBaie stocké : "+buildingAtPosition.berryStorage.ToString()+"/"+buildingAtPosition.maxBerryStorage.ToString();
		        break;
	        case BuildingType.Inventory :
		        descriptionBuilding.text = "Solide, spacieux et toujours un peu poussiéreux, l’entrepôt est le gardien silencieux de vos richesses. C’est là que les ressources sont soigneusement empilées, triées, puis oubliées… jusqu’à ce qu’on en ait désespérément besoin. Il fait le lien entre production et distribution, tout en servant parfois de repaire secret pour une sieste rapide entre deux livraisons.";
		        descriptionBuilding.text += "\n\n";
		        break;
	        case BuildingType.WoodCutter :
		        descriptionBuilding.text = "Ici, le bois chante… ou plutôt crie sous les lames affûtées des travailleurs. La scierie transforme les troncs bruts en planches bien droites, prêtes à bâtir l’avenir. Ça cogne, ça scie, ça sent bon le pin et la sueur. Sans elle, pas de maisons, pas de meubles, pas de progrès — juste des arbres très intimidants.";
		        Vector2 center = new Vector2(buildingAtPosition.positions[2][0], buildingAtPosition.positions[2][1]); 
		        float radius = 8f; 
		        HighlightTilesInRange(center, radius);
		        break;
	        case BuildingType.StoneQuarry :
		        descriptionBuilding.text = "Un lieu de travail où la sueur et la poussière se mêlent à la détermination. La carrière de pierre est le cœur battant de votre ville, fournissant les matériaux nécessaires pour bâtir des structures solides. Les travailleurs s’affairent, brisant les roches avec des outils rudimentaires, transformant la nature brute en ressources précieuses. Chaque bloc extrait est un pas vers l’avenir.";
		        break;
        }

        // Update other UI elements with buildingAtPosition data
        // For example:
        // woodStorage.text = buildingAtPosition.woodStorage.ToString();
        // stoneStorage.text = buildingAtPosition.stoneStorage.ToString();
        // etc.
    }
    
    List<Vector2Int> GetTilePositionsInRange(Vector2 buildingPosition, float radius)
    {
	    List<Vector2Int> positionsInRange = new List<Vector2Int>();

	    int minX = Mathf.FloorToInt(buildingPosition.x - radius);
	    int maxX = Mathf.CeilToInt(buildingPosition.x + radius);
	    int minY = Mathf.FloorToInt(buildingPosition.y - radius);
	    int maxY = Mathf.CeilToInt(buildingPosition.y + radius);

	    for (int x = minX; x <= maxX; x++)
	    {
		    for (int y = minY; y <= maxY; y++)
		    {
			    Vector2 tilePos = new Vector2(x, y);
			    float distance = Vector2.Distance(buildingPosition, tilePos);

			    if (distance <= radius)
			    {
				    positionsInRange.Add(new Vector2Int(x, y));
			    }
		    }
	    }

	    return positionsInRange;
    }
    public void HighlightTilesInRange(Vector2 center, float radius)
    {
	    List<Vector2Int> positionsInRange = GetTilePositionsInRange(center, radius);

	    foreach (Vector2Int pos in positionsInRange)
	    {
		    tilemap.SetColor(new Vector3Int(pos.x, pos.y, 0), highlightColor);
	    }
    }
    public void UnhighlightAllTiles()
    {
	    foreach (var pos in tilemap.cellBounds.allPositionsWithin)
	    {
		    if (tilemap.HasTile(pos))
		    {
			    tilemap.SetColor(pos, Color.white); // Ou ta couleur normale
		    }
	    }
    }





}
