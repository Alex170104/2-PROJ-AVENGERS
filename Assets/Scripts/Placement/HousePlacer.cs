using UnityEngine;
using UnityEngine.Tilemaps;

public class HousePlacer
{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public HousePlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlaceHouse(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null )
        {
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[1]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[2]);

             surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[3]);
             surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[4]);
    
             surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[5]);
             surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[6]);


            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[7]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[8]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[9]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[10]);

            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[11]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[12]);

            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[13]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[14]);

            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[16]);

            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[18]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[23]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[24]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[25]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[26]);
            
            
         
            
            
            
            
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}