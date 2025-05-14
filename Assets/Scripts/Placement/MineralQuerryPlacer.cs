using UnityEngine;
using UnityEngine.Tilemaps;

public class MineralQuerryPlacer
{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public MineralQuerryPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlaceMineralQuerry(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null )
        {
            
            // Stone 
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[9]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[9]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[9]);
            
            // Anvil 
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[1]);
            
            
            // Stone wall
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[2]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[4]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[5]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[7]);
            
            // Table 
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[12]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[11]);
            
            // Pickaxe 
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[13]);
            
            
            //Wall Left
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[14]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[16]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[17]);
            
            // Wall Right
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[19]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[21]);
            
            //Roof
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[22]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[23]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[24]);
            
            // Roof 
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[27]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[26]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[26]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[27]);
            
            // Front
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[28]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[29]);
            
            
            
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}