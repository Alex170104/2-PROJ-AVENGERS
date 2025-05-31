using UnityEngine;
using UnityEngine.Tilemaps;

public class WellPlacer
{

    private Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;
    private Tilemap surfaceBelow;
    public WellPlacer(Tilemap surfaceBelow, Tilemap surface, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surfaceBelow = surfaceBelow;
        this.surface = surface;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;
    }

    public void PlaceWell(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null )
        {
            // Mur gauche 
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[11]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[11]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[11]);
            
            // Mur droit 
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[12]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[12]);
            
            // Mur
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[25]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[30]);
            
            //Extension
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[17]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[12]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[13]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[12]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[14]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[16]);
            
            // Toit gauche 
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[18]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[19]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[20]);
            
            // Toit Milieu
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[7]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[6]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[24]);
            //Toit droite 
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[21]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[22]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[23]);
            
            
            // Puis 
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[0]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[1]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[2]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[3]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[4]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[5]);
            
            // Detail
            
            // Bush 
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[9]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[9]);
            
            // Tree
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[27]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[28]);
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[29]);
            
            // Waterbucket
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[8]);
            
            // Water
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[26]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[26]);
            
            
            
        }
        else {
            Debug.LogError("Le nombre de sprites du Well est moins de 6 !");
        }
    }
}