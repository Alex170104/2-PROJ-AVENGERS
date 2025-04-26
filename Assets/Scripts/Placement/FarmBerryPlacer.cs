using UnityEngine;
using UnityEngine.Tilemaps;

public class FarmBerryPlacer
{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;

    public FarmBerryPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;
    }

    public void PlaceFarmBerry(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length == 35)
        {
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[1]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[2]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[4]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[5]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[7]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[9]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[10]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[11]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[12]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[13]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[14]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[16]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[19]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[21]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[22]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[23]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[24]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[25]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[26]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[27]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[28]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[29]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[30]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[31]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[32]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[33]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[34]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO Woodcutter est différent de 35 !");
        }
    }
}