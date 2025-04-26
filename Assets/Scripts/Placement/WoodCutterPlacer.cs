using UnityEngine;
using UnityEngine.Tilemaps;

public class WoodCutterPlacer
{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;

    public WoodCutterPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;
    }

    public void PlaceWoodCutter(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length == 34)
        {
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[1]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[2]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[4]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[5]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[7]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[9]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[10]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[11]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[12]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[13]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[14]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[15]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[16]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[17]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[19]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[21]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[22]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[23]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[24]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[25]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[26]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[27]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[28]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[29]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[30]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[31]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[32]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[33]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO Woodcutter est différent de 34 !");
        }
    }
}