using UnityEngine;
using UnityEngine.UI;

public class informationsTiles : MonoBehaviour
{
    public Text tileName;
    public Text tileDescription;
    public Text tileWood;
    public Text tileStone;
    public Text type;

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
}
