using System.Collections.Generic;
using UnityEngine;


public interface IGridLayout
{
    List<Vector2Int> GetNeighbors(Vector2Int coordinates);
    Vector3 CellToWorld(Vector2Int coordinates);
    Vector2Int WorldToCell(Vector3 worldPosition);
    int Distance(Vector2Int x, Vector2Int y);
}

