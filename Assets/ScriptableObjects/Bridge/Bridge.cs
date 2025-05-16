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
    [SerializeField] private TileBase bridgeNotBreakHorizontal;
    [SerializeField] private TileBase bridgeNotBreakVertical;
    [SerializeField] private TileBase bridgeEdge;
    [SerializeField] private TileBase barrierHorizontal;
    [SerializeField] private TileBase barrierVertical;
    [SerializeField] private TileBase footBridge;
    [SerializeField] private TileBase footBridgeUp;
    [SerializeField] private TileBase shadow;
    
    private NavMeshSurface navMesh;
    
    private void Awake()
    {
        navMesh = FindFirstObjectByType<NavMeshSurface>();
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
                    surfaceTop.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), barrierHorizontal);
                    if (j == 0)
                    {
                        surface.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeEdge);
                    }
                    else
                    {
                        surface.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeEdge);
                        surface.SetTransformMatrix(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180)));
                    }
                }
                else
                {
                    walkable.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), shadow);
                    surfaceBelow.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeBreak);
                    surface.SetTile(new Vector3Int(bridge1PosX+i, bridge1PosY+j, 0), bridgeNotBreakHorizontal);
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
        for (int i = 0; i < 19; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (j == 0 || j == 3)
                {
                    surfaceTop.SetTile(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), barrierVertical);
                    if (j == 0)
                    {
                        surface.SetTile(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), bridgeEdge);
                        surface.SetTransformMatrix(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90)));
                    }
                    else
                    {
                        surface.SetTile(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), bridgeEdge);
                        surface.SetTransformMatrix(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90)));
                    }
                }
                else
                {
                    walkable.SetTile(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), shadow);
                    surfaceBelow.SetTile(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), bridgeBreak);
                    surfaceBelow.SetTransformMatrix(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90)));
                    surface.SetTile(new Vector3Int(bridge2PosX + j, bridge2PosY + i, 0), bridgeNotBreakVertical);
                }
                if (j >= 0 && j <= 1 && i > 0  && i < 18)
                {
                    surfaceBelow.SetTile(new Vector3Int(bridge2PosX + j - 1, bridge2PosY + i, 0), shadow);
                }
            }
        }
        
        navMesh.BuildNavMesh();
    }
}
