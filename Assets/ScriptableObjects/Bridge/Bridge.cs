using System;
using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;

public class Bridge : MonoBehaviour
{
    [SerializeField] private int posX;
    [SerializeField] private int posY;
    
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

    public void ConstructBridge1()
    {
        surfaceBelow.SetTile(new Vector3Int(posX+10, posY-1, 0), footBridge);
        surfaceBelow.SetTile(new Vector3Int(posX+10, posY, 0), footBridgeUp);
        surfaceBelow.SetTile(new Vector3Int(posX+12, posY-1, 0), footBridge);
        surfaceBelow.SetTile(new Vector3Int(posX+12, posY, 0), footBridgeUp);
        
        for (int i = 0; i < 23; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (j == 0 || j == 3)
                {
                    surfaceTop.SetTile(new Vector3Int(posX+i, posY+j, 0), barrier);
                    if (j == 0)
                    {
                        surface.SetTile(new Vector3Int(posX+i, posY+j, 0), bridgeEdge);
                    }
                    else
                    {
                        surface.SetTile(new Vector3Int(posX+i, posY+j, 0), bridgeEdge);
                        surface.SetTransformMatrix(new Vector3Int(posX+i, posY+j, 0), Matrix4x4.Rotate(Quaternion.Euler(180, 0, 0)));
                    }
                }
                else
                {
                    walkable.SetTile(new Vector3Int(posX+i, posY+j, 0), shadow);
                    surfaceBelow.SetTile(new Vector3Int(posX+i, posY+j, 0), bridgeBreak);
                    surface.SetTile(new Vector3Int(posX+i, posY+j, 0), bridgeNotBreak);
                    if (i > 5 && i < 15)
                    {
                        falaise.SetTile(new Vector3Int(posX + i, posY + j - 3, 0), shadow);
                    }
                }
            }
        }
        
        navMesh.BuildNavMesh();
    }
}
