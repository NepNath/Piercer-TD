using UnityEngine;


public enum CellType
{
    Buildable,
    Path,
    Blocked,
    Spawn,
    Base,
    
}

public class Cell
{
    public GameObject PlacedTower { get; private set; }
    public Vector2Int Coordinates { get; }
    public CellType Type { get; }


    public Cell(Vector2Int coordinates, CellType type)
    {
        Coordinates = coordinates;
        Type = type;
    }
}
