using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    private class Node
    {
        public Vector3Int position;
        public Node parent;
        public int gCost; // Coût du départ jusqu'à ce node
        public int hCost; // Estimation du coût jusqu'à la destination
        public int fCost => gCost + hCost;

        public Node(Vector3Int pos)
        {
            position = pos;
        }
    }

    // Directions en 8 (haut, bas, gauche, droite + diagonales)
    private static readonly Vector3Int[] directions = new Vector3Int[]
    {
        new Vector3Int(1, 0, 0),    // Droite
        new Vector3Int(-1, 0, 0),   // Gauche
        new Vector3Int(0, 1, 0),    // Haut
        new Vector3Int(0, -1, 0),   // Bas
        new Vector3Int(1, 1, 0),    // Diagonale haut-droite
        new Vector3Int(-1, 1, 0),   // Diagonale haut-gauche
        new Vector3Int(1, -1, 0),   // Diagonale bas-droite
        new Vector3Int(-1, -1, 0)   // Diagonale bas-gauche
    };

    public List<Vector3Int> FindPath(Vector3Int startPos, Vector3Int targetPos, infoTiles infoTiles)
    {
        Dictionary<Vector3Int, Node> openSet = new Dictionary<Vector3Int, Node>();
        HashSet<Vector3Int> closedSet = new HashSet<Vector3Int>();

        Node startNode = new Node(startPos);
        startNode.gCost = 0;
        startNode.hCost = GetDistance(startPos, targetPos);

        openSet.Add(startPos, startNode);

        while (openSet.Count > 0)
        {
            // Trouver le node avec le plus petit fCost
            Node currentNode = null;
            foreach (var node in openSet.Values)
            {
                if (currentNode == null || node.fCost < currentNode.fCost)
                {
                    currentNode = node;
                }
            }

            if (currentNode.position == targetPos)
            {
                return RetracePath(currentNode);
            }

            openSet.Remove(currentNode.position);
            closedSet.Add(currentNode.position);

            foreach (var dir in directions)
            {
                Vector3Int neighborPos = currentNode.position + dir;
                
                // Vérifie que la case est marchable
                if (!infoTiles.AvailableZone(neighborPos) || closedSet.Contains(neighborPos))
                    continue;

                int tentativeGCost = currentNode.gCost + GetDistance(currentNode.position, neighborPos);

                if (openSet.TryGetValue(neighborPos, out Node neighborNode))
                {
                    if (tentativeGCost < neighborNode.gCost)
                    {
                        neighborNode.gCost = tentativeGCost;
                        neighborNode.parent = currentNode;
                    }
                }
                else
                {
                    neighborNode = new Node(neighborPos);
                    neighborNode.gCost = tentativeGCost;
                    neighborNode.hCost = GetDistance(neighborPos, targetPos);
                    neighborNode.parent = currentNode;
                    openSet.Add(neighborPos, neighborNode);
                }
            }
        }

        // Pas de chemin trouvé
        return null;
    }

    private static List<Vector3Int> RetracePath(Node endNode)
    {
        List<Vector3Int> path = new List<Vector3Int>();
        Node currentNode = endNode;

        while (currentNode != null)
        {
            path.Add(currentNode.position);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        return path;
    }

    // Distance "mouvement 8 directions" style
    private static int GetDistance(Vector3Int a, Vector3Int b)
    {
        int dstX = Mathf.Abs(a.x - b.x);
        int dstY = Mathf.Abs(a.y - b.y);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY); // diagonale coûte 14, orthogonal coûte 10
        return 14 * dstX + 10 * (dstY - dstX);
    }
}
