using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Grid : MonoBehaviour
{
    public NodeText nodePrefab;
    NodeText[,] visuals;

    public float nodeRadius;
    public Vector2 gridWorldSize;
    public LayerMask unwalkableMask;
    Node[,] grid;

    private float nodeDiameter;
    int gridSizeX, gridSizeY;
    private void Start()
    {
        nodeDiameter = nodeRadius * 2;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
        CreateGrid();
    }

    private void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];
        visuals = new NodeText[gridSizeX, gridSizeY];
        Vector3 worldBottomLeft = transform.position - Vector3.right * gridWorldSize.x/2 - Vector3.forward * gridWorldSize.y/2;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius);
                bool walkable = !(Physics.CheckSphere(worldPoint, nodeRadius, unwalkableMask));
                grid[x,y] = new Node(walkable, worldPoint, x, y);
                visuals[x, y] = Instantiate(nodePrefab, worldPoint, Quaternion.identity);
                visuals[x, y].transform.localScale = Vector3.one * (nodeDiameter - 0.1f);
            }
        }
    }

    public Node GetNodeFromWorldPoint(Vector3 position)
    {
        float percentX = (position.x + gridWorldSize.x / 2) / gridWorldSize.x;
        float percentY = (position.z + gridWorldSize.y / 2) / gridWorldSize.y;

        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);

        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);

        return grid[x,y];
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();
        for (int x = -1; x <= 1; x++){
            for (int y = -1; y <= 1; y++){
                if (x == 0 && y == 0)
                    continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
                {
                    neighbours.Add(grid[checkX, checkY]);
                }
            }
        }

        return neighbours;
    }

    public List<Node> path;
    public List<Node> openSet;
    public HashSet<Node> closedSet;
    public bool showCosts = true;

    private void LateUpdate()
    {
        foreach (Node n in grid)
        {
            bool isOpen = openSet != null && openSet.Contains(n);
            bool isClosed = closedSet != null && closedSet.Contains(n);

            Color color = Color.white;
            if (!n.walkable) color = Color.black;
            else if (path != null && path.Contains(n)) color = Color.blue;
            else if (isOpen) color = Color.yellow;
            else if (isClosed) color = Color.magenta;

            string label = "";
            if (showCosts && (isOpen || isClosed))
                label = "G: " + n.gCost + "\nH: " + n.hCost + "\nF: " + n.fCost;

            visuals[n.gridX, n.gridY].Draw(color, label);
        }
    }
}
