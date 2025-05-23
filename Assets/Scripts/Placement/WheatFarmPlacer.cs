using UnityEngine;
using UnityEngine.Tilemaps;

public class WheatFarmPlacer

{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public WheatFarmPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlaceWheatFarm(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null)
        {
                surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[0]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}