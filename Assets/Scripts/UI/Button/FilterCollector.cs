using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;


public class FilterCollector : MonoBehaviour {
    
    public RectTransform contentParent; 
    public Font font; 
    private int buttonIndex = 0;
    
    private HashSet<string> uniqueFilters = new HashSet<string>();
    private List<buttonBuilding> allBuildingButtons = new List<buttonBuilding>();

    public void Start()
    {
        
        buttonBuilding[] allButtons = FindObjectsOfType<buttonBuilding>();
        
        buttonBuilding[] foundButtons = FindObjectsOfType<buttonBuilding>();
        allBuildingButtons.AddRange(foundButtons);
        CreateShowAllButton();
        foreach (buttonBuilding button in allButtons)
        {
            if (!string.IsNullOrEmpty(button.filter) && !uniqueFilters.Contains(button.filter))
            {
                uniqueFilters.Add(button.filter);
                CreateButton(button.filter);
            }
        }



        // Exemple : afficher le nombre de filters trouvés
        Debug.Log("Total de filters : " + uniqueFilters.Count);
    }
    
    public void CreateButton(string buttonText)
    {
        GameObject buttonGO = new GameObject("ButtonFilter" + buttonText, typeof(RectTransform), typeof(Button), typeof(Image));
        buttonGO.transform.SetParent(contentParent, false);

        RectTransform rt = buttonGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300, 60);

        // Créer le texte
        GameObject textGO = new GameObject("ButtonText", typeof(RectTransform));
        textGO.transform.SetParent(buttonGO.transform, false);
        textGO.AddComponent<CanvasRenderer>(); // <-- indispensable pour que le texte s'affiche

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = buttonText;
        tmp.fontSize = 24;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;

        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // Action du bouton
        Button btn = buttonGO.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            Debug.Log("Bouton '" + buttonText + "' cliqué !");
            ApplyFilter(buttonText);
        });

    }
    
    private void ApplyFilter(string selectedFilter)
    {
        foreach (var building in allBuildingButtons)
        {
            if (building.filter.ToLower() == selectedFilter.ToLower())
            {
                building.gameObject.SetActive(true); 
            }
            else
            {
                building.gameObject.SetActive(false); 
            }
        }
    }
    
    public void CreateShowAllButton()
    {
        GameObject buttonGO = new GameObject("ButtonShowAll", typeof(RectTransform), typeof(Button), typeof(Image));
        buttonGO.transform.SetParent(contentParent, false);

        RectTransform rt = buttonGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300, 60);

        GameObject textGO = new GameObject("ButtonText", typeof(RectTransform));
        textGO.transform.SetParent(buttonGO.transform, false);

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "TOUT AFFICHER";
        tmp.fontSize = 24;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;

        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        Button btn = buttonGO.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            Debug.Log("Affichage de tous les boutons !");
            ShowAllBuildings();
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