using UnityEngine;
using UnityEngine.Tilemaps;

public class WindMillPlacer

{
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;

    public WindMillPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;
    }

    public void PlaceWindMill(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null)
        {
            
            //Gauche
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[0]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[1]);
            
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[2]);
            
            // Droite
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[3]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[4]);
            
            // Bas
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[5]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[6]);
            
            // Haut
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[7]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[8]);
            
            // Orange Gauche
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[9]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[10]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[11]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[12]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[13]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[14]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[15]);
            
            // Orange Droite
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[16]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[19]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[21]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[22]);
            
            // Wall
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[23]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[24]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[23]);
            
            // Red Tower
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[9]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[9]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[9]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[16]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[16]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[16]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[23]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[23]);
            
            // Red Tower Top
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[25]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[12]);
            
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[26]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[28]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[27]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[19]);
            
            
            
            
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
}