using UnityEngine;
using UnityEngine.Tilemaps;

public class FishingHutPlacer
{

    private Tilemap surface;


    public FishingHutPlacer(Tilemap surface)
    {
        this.surface = surface;
    }

    public void PlaceFishingHut(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length == 6)
        {
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[0]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[2]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[4]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[5]);
        }
        else {
            Debug.LogError("Le nombre de sprites du Well est moins de 6 !");
        }
    }
}