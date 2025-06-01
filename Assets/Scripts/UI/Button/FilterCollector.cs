using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;


public class FilterCollector : MonoBehaviour {
    
    public RectTransform contentParent; 
    public TMP_FontAsset font; 
    private int buttonIndex = 0;
    
    public Sprite defaultSprite;     
    public Sprite selectedSprite;    

    private string currentFilter = "";
    
    private HashSet<string> uniqueFilters = new HashSet<string>();
    private List<buttonBuilding> allBuildingButtons = new List<buttonBuilding>();

    public void Start()
    {
        buttonBuilding[] allButtons = FindObjectsOfType<buttonBuilding>();

        buttonBuilding[] foundButtons = FindObjectsOfType<buttonBuilding>();
        allBuildingButtons.AddRange(foundButtons);

        // 1. Définir le filtre par défaut
        currentFilter = "tout afficher";

        // 2. Créer d'abord le bouton TOUT AFFICHER
        CreateShowAllButton();

        // 3. Créer les boutons des filtres uniques
        foreach (buttonBuilding button in allButtons)
        {
            if (!string.IsNullOrEmpty(button.filter) && !uniqueFilters.Contains(button.filter))
            {
                uniqueFilters.Add(button.filter);
                CreateButton(button.filter);
            }
        }

        // 4. Appliquer le filtre par défaut
        ShowAllBuildings();
        UpdateButtonVisuals();

        Debug.Log("Total de filters : " + uniqueFilters.Count);
    }

    
    public void CreateButton(string buttonText)
    {
        GameObject buttonGO = new GameObject("ButtonFilter" + buttonText, typeof(RectTransform), typeof(Button), typeof(Image));
        buttonGO.transform.SetParent(contentParent, false);

        RectTransform rt = buttonGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(260, 50); // Taille un peu plus petite

        // Ajoute le sprite par défaut
        Image img = buttonGO.GetComponent<Image>();
        img.sprite = defaultSprite;
        img.type = Image.Type.Sliced;

        // Texte
        GameObject textGO = new GameObject("ButtonText", typeof(RectTransform));
        textGO.transform.SetParent(buttonGO.transform, false);
        textGO.AddComponent<CanvasRenderer>();

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = buttonText;
        tmp.fontSize = 20;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;
        tmp.font = font; 

        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // Stocke l'image pour plus tard (si besoin)
        Button btn = buttonGO.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            Debug.Log("Bouton '" + buttonText + "' cliqué !");
            currentFilter = buttonText;
            ApplyFilter(buttonText);
            UpdateButtonVisuals();
        });
    }
    
    private void ApplyFilter(string selectedFilter)
    {
        foreach (var building in allBuildingButtons)
        {
             
            if (building.filter.ToLower() == selectedFilter.ToLower() || building.buildingChoose.ToLower() == "souris" )
            {
                building.gameObject.SetActive(true); 
            }
            else 
            {
                building.gameObject.SetActive(false); 
            }
        }
    }
    
    private void UpdateButtonVisuals()
    {
        foreach (Transform child in contentParent)
        {
            Button btn = child.GetComponent<Button>();
            if (btn != null)
            {
                Image img = btn.GetComponent<Image>();
                if (img != null)
                {
                    TextMeshProUGUI tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
                    if (tmp != null && tmp.text == currentFilter)
                    {
                        img.sprite = selectedSprite;
                    }
                    else
                    {
                        img.sprite = defaultSprite;
                    }
                }
            }
        }
    }

    
    public void CreateShowAllButton()
    {
        GameObject buttonGO = new GameObject("ButtonShowAll", typeof(RectTransform), typeof(Button), typeof(Image));
        buttonGO.transform.SetParent(contentParent, false);

        RectTransform rt = buttonGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(260, 50); // même taille que les autres

        Image img = buttonGO.GetComponent<Image>();
        img.sprite = defaultSprite;
        img.type = Image.Type.Sliced;

        GameObject textGO = new GameObject("ButtonText", typeof(RectTransform));
        textGO.transform.SetParent(buttonGO.transform, false);
        textGO.AddComponent<CanvasRenderer>();

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "tout afficher";
        tmp.fontSize = 20;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;
        tmp.font = font;

        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        Button btn = buttonGO.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            Debug.Log("Affichage de tous les boutons !");
            currentFilter = "tout afficher";
            ShowAllBuildings();
            UpdateButtonVisuals();
        });
    }

    
    private void ShowAllBuildings()
    {
        foreach (var building in allBuildingButtons)
        {
            building.gameObject.SetActive(true);
        }
    }




}