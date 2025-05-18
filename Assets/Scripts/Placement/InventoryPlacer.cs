using UnityEngine;
using UnityEngine.Tilemaps;

public class InventoryPlacer
{
    private Tilemap surface;
    private Tilemap surfaceBelow;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;
    public InventoryPlacer(Tilemap surfaceBelow,Tilemap surface, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surface = surface;
        this.surfaceBelow = surfaceBelow;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;
    }

    public void PlaceInventory(Vector3Int gridPosition, TileBase[] sprites)
{
    if (sprites != null)
    {
        //Barrier
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[0]);
        surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[1]);
        surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[2]);
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[3]);
        surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[3]);
        surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[3]);
        surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[4]);
        surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[1]);
        surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[1]);
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[5]);
        
        // Bath 
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[6]);
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[7]);
        
        //Berry
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[8]);
        
        // Crate
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[9]);
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[10]);
        surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[12]);
        
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[10]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[11]);
        
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[13]);
        surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[14]);
        
        // House
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[15]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[15]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[15]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[16]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[17]);
        
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[18]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[19]);
        
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[20]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[20]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[20]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[21]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[22]);
        
        surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[23]);
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[23]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[24]);
        
        // Ladder
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[25]);
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[25]);
        
        
        
        
    }
    else
    {
        Debug.LogError("Le nombre de sprites du Forgery est insuffisant !");
    }
}
}