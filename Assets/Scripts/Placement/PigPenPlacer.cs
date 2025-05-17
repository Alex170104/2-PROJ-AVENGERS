using UnityEngine;
using UnityEngine.Tilemaps;

public class PigPenPlacer

{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public PigPenPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlacePigPen(Vector3Int gridPosition, TileBase[] sprites)
    {
        Matrix4x4 rotationMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180));
        Matrix4x4 rotation90 = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90));
        Matrix4x4 rotation270 = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 270));
        if (sprites != null)
        {
            // Border
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[10]);
            surfaceBelow.SetTransformMatrix(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, rotation270);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[0]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[0]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[0]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[10]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[0]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[0]);
            
            // Barrier
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[2]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[4]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[5]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[5]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[5]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[7]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[6]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[1]);
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, rotationMatrix);
            
            // Floor
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[8]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[8]);
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, rotation270);
            
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[8]);
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, rotationMatrix);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[8]);
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, rotationMatrix);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[8]);
            surface.SetTransformMatrix(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, rotation90);
            
            // Floor inside
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[9]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[9]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[9]);
            
            // Bath
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[11]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[12]);
            
            // Berry
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[13]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[13]);
            
            // Rock
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[14]);
            
            
            
            
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}