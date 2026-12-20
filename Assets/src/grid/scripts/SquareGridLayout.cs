using System.Collections.Generic;
using UnityEngine;

public class SquareGridLayout : IGridLayout
{
    private readonly float _cellsSize;
    
    public List<Vector2Int> GetNeighbors(Vector2Int coordinates)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();

        neighbors.Add(coordinates + Vector2Int.up);
        neighbors.Add(coordinates + Vector2Int.down);
        neighbors.Add(coordinates + Vector2Int.left);
        neighbors.Add(coordinates + Vector2Int.right);

        return neighbors;
    }

    public Vector3 CellToWorld(Vector2Int coordinates)
    {
        float worldX = coordinates.x * _cellsSize + _cellsSize / 2f;
        float worldZ = coordinates.y * _cellsSize + _cellsSize / 2f;

        Vector3 cell()

        return cell;
    }

    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        throw new System.NotImplementedException();
    }

    public int Distance(Vector2Int x, Vector2Int y)
    {
        throw new System.NotImplementedException();
    }

    public SquareGridLayout(float cellsSize)
    {
        _cellsSize = cellsSize;
    }
}
