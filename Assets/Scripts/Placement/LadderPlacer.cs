using UnityEngine;
using UnityEngine.Tilemaps;

public class LadderPlacer
{
    private Tilemap surface;

    public LadderPlacer(Tilemap surface)
    {
        this.surface = surface;
    }

    public void PlaceLadder(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites.Length == 3)
        {
            surface.SetTile(gridPosition, sprites[0]);    
        }
        else {
            Debug.LogError("Le nombre de sprites du GO Ladder est différent de 3 !");
        }
    }
}