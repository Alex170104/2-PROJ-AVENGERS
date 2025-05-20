using UnityEngine;
using UnityEngine.Tilemaps;

public class PathPlacer
{
    private Tilemap surface;

    public PathPlacer(Tilemap surface)
    {
        this.surface = surface;
    }

    public void PlacePath(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites.Length == 1)
        {
            surface.SetTile(gridPosition, sprites[0]);    
        }
        else {
            Debug.LogError("Le nombre de sprites du GO Path est différent de 1 !");
        }
    }
}   