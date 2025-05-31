using UnityEngine;
using UnityEngine.Tilemaps;

public class PathPlacer
{
    private Tilemap surface;
    private Tilemap surfaceBelow;

    public PathPlacer(Tilemap surface, Tilemap surfaceBelow)
    {
        this.surface = surface;
        this.surfaceBelow = surfaceBelow;
    }

    public void PlacePath(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites.Length == 1)
        {
            surfaceBelow.SetTile(gridPosition, null);
            surface.SetTile(gridPosition, sprites[0]);
        }
        else {
            Debug.LogError("Le nombre de sprites du GO Path est différent de 1 !");
        }
    }
}