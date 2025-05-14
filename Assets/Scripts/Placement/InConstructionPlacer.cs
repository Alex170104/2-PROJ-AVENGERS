using UnityEngine;
using UnityEngine.Tilemaps;

public class inConstructionPlacer
{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public inConstructionPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlaceInConstruction(Vector3Int gridPosition, TileBase[] sprites)
    {
        Matrix4x4 rotation180 = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180));
        Matrix4x4 rotation90 = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90));
        Matrix4x4 rotation270 = Matrix4x4.Rotate(Quaternion.Euler(0, 0,270));
        Debug.Log(sprites.Length);
        
        if (sprites != null)
        {
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[11]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[0]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[1]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[12]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[10]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[2]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[8]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[13]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[10]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[7]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[7]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[3]);

            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[13]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[9]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[6]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[6]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[4]);

            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[13]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[14]);
            //
            // SOL
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[16]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[18]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[17]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[17]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[17]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[18]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[17]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[16]);
            
            // Appliquer une rotation de 180 degrés à la tile
            
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, rotation90);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, rotation90);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, rotation90);
            
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, rotation270);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, rotation270);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, rotation270);
            
            
            // surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, rotation90);
            
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, rotation180);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, rotation180);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, rotation180);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, rotation180);
            
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}