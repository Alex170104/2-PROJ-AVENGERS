using UnityEngine;
using UnityEngine.Tilemaps;

public class HenHousePlacer
{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;

    public HenHousePlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;

    }

    public void PlaceHenHouse(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null)
        {
            Debug.Log("test");
            // Barrier
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[0]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[5]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[2]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[3]);
            
            //Berry
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[7]);
            
            // HenHouse Left
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[9]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[10]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[11]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[11]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[12]);
            
            // HenHouse Right
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[13]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[14]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[15]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[15]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[16]);
            
            // HenHouse Top
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[17]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[17]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[17]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[17]);
            
            // HenHouse Bottom
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[19]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[20]);
            
            // Chicken
            
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[21]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[22]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[23]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[24]);
            
            // Ladder 
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[25]);
            
            
            
            
            
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}