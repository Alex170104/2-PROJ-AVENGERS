using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Bridge : MonoBehaviour
{
    [SerializeField] private int bridge1PosX;
    [SerializeField] private int bridge1PosY;
    [SerializeField] private int bridge2PosX;
    [SerializeField] private int bridge2PosY;
    
    [SerializeField] private Tilemap walkable;
    [SerializeField] private Tilemap surfaceBelow;
    [SerializeField] private Tilemap surface;
    [SerializeField] private Tilemap surfaceTop;
    [SerializeField] private Tilemap falaise;
    
    [SerializeField] private TileBase bridgeBreak;
    [SerializeField] private TileBase bridgeNotBreak;
    [SerializeField] private TileBase bridgeEdge;
    [SerializeField] private TileBase barrier;
    [SerializeField] private TileBase footBridge;
    [SerializeField] private TileBase footBridgeUp;
    [SerializeField] private TileBase shadow;
    
    private NavMeshSurface navMesh;
    
    private void Awake()
    {
        navMesh = FindFirstObjectByType<NavMeshSurface>();
    }
    
    private void Start()
    {
        ConstructBridge1();
        //ConstructBridge2();
    }

    public void ConstructBridge1()
    {
        surfaceBelow.SetTile(new Vector3Int(bridge1PosX+10, bridge1PosY-1, 0), footBridge);
        surfaceBelow.SetTile(new Vector3Int(bridge1PosX+10, bridge1PosY, 0), footBridgeUp);
        surfaceBelow.SetTile(new Vector3Int(bridge1PosX+12, bridge1PosY-1, 0), footBridge);
        surfaceBelow.SetTile(new Vector3Int(bridge1PosX+12, bridge1PosY, 0), footBridgeUp);
        
        for (int i = 0; i < 23; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (j == 0 || j == 3)
                {
                    surfaceTop.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), barrier);
                    if (j == 0)
                    {
                        surface.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeEdge);
                    }
                    else
                    {
                        surface.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeEdge);
                        surface.SetTransformMatrix(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), Matrix4x4.Rotate(Quaternion.Euler(180, 0, 0)));
                    }
                }
                else
                {
                    walkable.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), shadow);
                    surfaceBelow.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeBreak);
                    surface.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeNotBreak);
                    if (i > 5 && i < 15)
                    {
                        falaise.SetTile(new Vector3Int(bridge1PosX + i, bridge1PosY + j - 3, 0), shadow);
                    }
                }
            }
        }
        
        navMesh.BuildNavMesh();
    }
    
    public void ConstructBridge2()
    {
        for (int i = 0; i < 23; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                
            }
        }
        
        navMesh.BuildNavMesh();
    }
}
