using System;
using UnityEngine;
using UnityEngine.UI;

public class informationsTiles : MonoBehaviour
{
    public Text tileName;
    public Text tileDescription;
    public Text tileWood;
    public Text tileStone;
    public Text type;

    public Text wood;
    public Text stone;
    public Text woodStorage;
    public Text stoneStorage;

    public void Start()
    {
        tileName.text = "";
        tileDescription.text = "";
        tileWood.text = "";
        tileStone.text = "";
        type.text = "";
        wood.text = "";
        stone.text = "";
        woodStorage.text = "";
        stoneStorage.text = "";
    }

    public void displayName(string name)
    {
        tileName.text = name;
    }
    public void displayInformations(string name, string description, int wood, int stone, string typeTile)
    {
        tileName.text = name;
        tileDescription.text = description;
        tileWood.text = "Wood: " + wood;
        tileStone.text = "Stone: " + stone;
        type.text = "Type: " + typeTile;
    }
    
    public void displayRessources(int wood, int stone, int woodStorage, int stoneStorage)
    {
        this.wood.text = "Wood: " + wood;
        this.stone.text = "Stone: " + stone;
        this.woodStorage.text = "Wood Storage: " + woodStorage;
        this.stoneStorage.text = "Stone Storage: " + stoneStorage;
    }
    
}
