using System.Collections.Generic;
using UnityEngine;

public class GridService : MonoBehaviour
{
    private Dictionary<Vector2Int, Cell> _cells = new Dictionary<Vector2Int, Cell>();
    [SerializeField] private int gridHeight, gridWidth;


    private void Awake()
    {
        GenerateGrid(gridHeight, gridWidth);
        Debug.Log(_cells.Count);
    }

    
    /// <summary>
    /// Generate a square grid based on the height and width parameters
    /// </summary>
    /// <param name="height">height of the grid</param>
    /// <param name="width">width of the grid</param>
    private void GenerateGrid(int height, int width)
    {
        _cells.Clear();
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int newCoordinate = new Vector2Int(x, y);
                Cell currentCell = new Cell(newCoordinate, CellType.Buildable);
                _cells.Add(newCoordinate, currentCell);
            }
        }
    }

    /// <summary>
    /// Gets the cell of said coordonates
    /// </summary>
    /// <param name="cellCoordinates">Vector2Int - Coordinates of the cell that will be returned</param>
    /// <returns>Returns the cell if the coordinates match one, returns null if coordinates are out of bound</returns>
    public Cell GetCell(Vector2Int cellCoordinates)
    {
        if (_cells.TryGetValue(cellCoordinates, out Cell cell))
        {
            return cell;
        }
        return null;
    }
}
