using UnityEngine;
using UnityEngine.Tilemaps;

public class ForgeryPlacer
{
    private Tilemap surface;
    private Tilemap surfaceBelow;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;
    public ForgeryPlacer(Tilemap surface, Tilemap surfaceBelow, Tilemap surfaceTop, Tilemap surfaceTop2)
    {
        this.surface = surface;
        this.surfaceBelow = surfaceBelow;
        this.surfaceTop = surfaceTop;
        this.surfaceTop2 = surfaceTop2;
    }

    public void PlaceForgery(Vector3Int gridPosition, TileBase[] sprites)
{
    if (sprites != null)
    {
        //Anvil 
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[15]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[16]); // (0,0)
        
        //WaterBucket
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[18]); // (0,0)
        
        //Fireplace 
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[17]); // (0,0)
        surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[17]); // (0,0)
        
        //StonePlace
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[19]); // (0,0)
        surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[20]); // (0,0)
        surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[21]); // (0,0)
        
        //Stand 
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[22]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[23]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[24]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[25]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[26]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[27]); // (0,0)
        //Sword
        surfaceTop2.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[28]); // (0,0)
        
        //Crate 
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[29]); // (0,0)
        surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[30]); // (0,0)
        
        // Colonne gauche
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1 , sprites[0]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[1]); // (1,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[2]); // (2,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[3]); // (3,0)
        
        //Colonne droite
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[4]); // (0,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[5]); // (1,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[6]); // (2,0)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[7]); // (3,0)
        
        // Bordure haut
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[8]); // (3,1)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[8]); // (3,2)

        // Milieu toit
        surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[9]); // (2,1)
        surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[9]); // (2,2)

        // Bas toit
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[10]); // (1,1)
        surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[10]); // (1,2)
        
        // Milieu Mur
        surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[12]); // (1,1)
        surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[13]); // (1,2)
        
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[12]); // (0,2
        surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[14]); // (0,1)
    }
    else
    {
        Debug.LogError("Le nombre de sprites du Forgery est insuffisant !");
    }
}
}