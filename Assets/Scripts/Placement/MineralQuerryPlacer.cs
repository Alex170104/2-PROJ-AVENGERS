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
        Matrix4x4 rotation90 = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90));
        if (sprites != null)
        {
            
            // Rail 
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[0]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[2]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[2]);
            
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, rotation90);
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, rotation90);
            
            // Wagon
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[3]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[4]);
            
            // Wall Left
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[5]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[5]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[6]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[7]);
            
            // Roof Left
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[8]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[8]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[9]);
            
            // Roof mid 
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[10]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[11]);
            
            // Roof Right
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[8]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[9]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[8]);
            
            // Wall Right 
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[12]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[12]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[13]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[14]);
            
            // Wall mid
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[15]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[5]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[7]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[8]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[14]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[12]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[16]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[18]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[20]);
        }
        else {
            Debug.LogError("Pas de sprites fournis pour le placement du Mineral Querry !");
        }
    }
}