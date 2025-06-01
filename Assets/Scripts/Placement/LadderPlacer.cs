using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LadderPlacer
{
    private Tilemap surface;
    private Tilemap grotte;
    private Tilemap walkable;
    private NavMeshSurface navMesh;

    public LadderPlacer(Tilemap surface, Tilemap grotte, Tilemap walkable)
    {
        this.surface = surface;
        this.grotte = grotte;
        this.walkable = walkable;
    }

    public void PlaceLadder(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites.Length == 4)
        {
            surface.SetTile(gridPosition + Vector3Int.up * 2, sprites[0]);
            surface.SetTile(gridPosition + Vector3Int.up * 1, sprites[1]);
            grotte.SetTile(gridPosition + Vector3Int.up * 0, sprites[2]);
            walkable.SetTile(gridPosition + Vector3Int.up * 1, sprites[3]);
            walkable.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.left, sprites[3]);
            walkable.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right, sprites[3]);
            
            navMesh = Object.FindFirstObjectByType<NavMeshSurface>();
            navMesh.BuildNavMesh();
        }
        else {
            Debug.LogError("Le nombre de sprites du GO Ladder est différent de 4 !");
        }
    }
}