using UnityEngine;
using UnityEngine.Tilemaps;

public class WheatFarmPlacer

{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;

    public WheatFarmPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
    }

    public void PlaceWheatFarm(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null)
        {
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[0]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[1]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[2]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[3]);
                
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[4]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[5]);
                
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[6]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[7]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[8]);
                
                surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[9]);
                surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[9]);
                
                
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[10]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[11]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[12]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[13]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[14]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[15]);
                surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[15]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[16]);
                
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[17]);
                surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[18]);
                
                //DOOR
                surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[19]);
                surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[19]);
                Matrix4x4 flipX = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(-1, 1, 1));
                surface.SetTransformMatrix(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, flipX);
                
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[20]);
                surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[20]);
                
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[23]);
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[23]);
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[23]);
                
                //BUSH
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[21]);
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[21]);
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[21]);
                
                surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[22]);
                
                
                
                
                
            
                
                
      
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}