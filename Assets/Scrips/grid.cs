using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Grid<TGridObject>
{
    private int width;
    private int height;
    private float cellSize;
    private Vector3 originPosition;
    private TGridObject[,] gridArray;

    public Grid(int width, int height, float cellSize, Vector3 originPosition, Func<Grid<TGridObject>, int, int, TGridObject> createGridObject)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPosition = originPosition;

        gridArray = new TGridObject[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                gridArray[x, y] = createGridObject(this, x, y);
            }
        }
    }

    public int GetWidth() => width;
    public int GetHeight() => height;
    public float GetCellSize() => cellSize;

    public Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x, y) * cellSize + originPosition;
    }

    public void GetXY(Vector3 worldPosition, out int x, out int y)
    {
        Vector3 relativePosition = worldPosition - originPosition;
        x = Mathf.FloorToInt(relativePosition.x / cellSize);
        y = Mathf.FloorToInt(relativePosition.y / cellSize);
    }

    public bool IsPositionValid(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    public void SetGridObject(int x, int y, TGridObject value)
    {
        if (IsPositionValid(x, y))
        {
            gridArray[x, y] = value;
        }
    }

    public TGridObject GetGridObject(int x, int y)
    {
        if (IsPositionValid(x, y))
        {
            return gridArray[x, y];
        }
        return default;
    }

    public TGridObject GetGridObject(Vector3 worldPosition)
    {
        GetXY(worldPosition, out int x, out int y);
        return GetGridObject(x, y);
    }

#if UNITY_EDITOR
    public void DrawDebug(List<PathNode> path = null)
    {
        Gizmos.color = Color.gray;

        // Vẽ grid
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = GetWorldPosition(x, y) + Vector3.one * cellSize * 0.5f;
                Gizmos.DrawWireCube(worldPos, Vector3.one * cellSize);

                if (gridArray[x, y] is PathNode pathNode)
                {
                    string label = pathNode.isWalkable ? "0" : "1";
                    Color textColor = pathNode.isWalkable ? Color.white : Color.red;
                    DrawLabel(worldPos, label, textColor);
                }
            }
        }

        // Vẽ đường đi
        if (path != null)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector3 start = GetWorldPosition(path[i].x, path[i].y) + Vector3.one * cellSize * 0.5f;
                Vector3 end = GetWorldPosition(path[i + 1].x, path[i + 1].y) + Vector3.one * cellSize * 0.5f;
                Gizmos.DrawLine(start, end);
            }
        }
    }

    private void DrawLabel(Vector3 position, string text, Color color)
    {
        var style = new GUIStyle();
        style.normal.textColor = color;
        style.alignment = TextAnchor.MiddleCenter;
        Handles.Label(position, text, style);
    }
#endif
}
