using UnityEngine;


public class buttonBuilding : MonoBehaviour
{
        public string buildingChoose;
        public string filter=null;
        
        public void build()
        { 
                MapManager infoButton = FindObjectOfType<MapManager>(); 
                infoButton.Initialize(buildingChoose.ToLower());
    
                Debug.Log("Le bouton campfire a été cliqué !");
        }
}
    
    
