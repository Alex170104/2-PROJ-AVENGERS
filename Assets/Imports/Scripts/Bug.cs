using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Bug : MonoBehaviour
{
    private MapManager mapManager;

    [SerializeField] 
    private float moveTime;

    [SerializeField] 
    private float baseSpeed;

    private float moveCounter;

    private void Awake()
    {
        mapManager = FindObjectOfType<MapManager>();
    }

    private Vector3 targetPosition;

    private void Start()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        Vector3Int? destinationTile = FindDestinationTile();
        if (destinationTile.HasValue)
        {
            Vector3 destinationTileWithOffset = (Vector3)destinationTile.Value + new Vector3(0.5f, 0.5f, 0f);
            // print(destinationTileWithOffset);
        }
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            Vector3Int? pathPosition = GetPathPositionNear();

            if (pathPosition.HasValue)
            {
                
                targetPosition = mapManager.map.CellToWorld(pathPosition.Value) + new Vector3(0.5f, 0.5f, 0);
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, baseSpeed * Time.deltaTime);
    }

    private Vector3Int? GetPathPositionNear()
    {
        Vector3Int currentGridPosition = mapManager.map.WorldToCell(transform.position);

        Vector3Int[] adjacentPositions = new Vector3Int[]
        {
            currentGridPosition + Vector3Int.up,
            currentGridPosition + Vector3Int.down,
            currentGridPosition + Vector3Int.left,
            currentGridPosition + Vector3Int.right
        };

        foreach (var position in adjacentPositions)
        {
            TileBase tile = mapManager.map.GetTile(position);
            if (tile != null && tile.name == "Overworld_17")
            {
                return position;
            }
        }

        return null;
    }
    
    private Vector3Int? FindDestinationTile()
    {
        foreach (var pos in mapManager.map.cellBounds.allPositionsWithin)
        {
            TileBase tile = mapManager.map.GetTile(pos);
            if (tile != null && tile.name == "Overworld_1")
            {
                return pos;
            }
        }
        return null;
    }
    
    
    
}
