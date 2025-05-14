using UnityEngine;
using UnityEngine.Tilemaps;

public class WindMillPlacer

{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public WindMillPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlaceWindMill(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null)
        {
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[0]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[2]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[3]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}