using UnityEngine;

public class GridMap : MonoBehaviour
{
    [Header("Grid")]
    public int width = 28;
    public int height = 31;
    public float tileSize = 1f;

    // Walkability of grid (true = walkable)
    public bool[,] walkable;

    public Vector3 GridToWorld(Vector2Int g)
    {
        return transform.position + new Vector3(g.x * tileSize + tileSize * 0.5f, g.y * tileSize + tileSize * 0.5f, 0f);
    }

    public Vector2Int WorldToGrid(Vector3 world)
    {
        Vector3 local = world - transform.position;
        int x = Mathf.RoundToInt(local.x / tileSize - 0.5f);
        int y = Mathf.RoundToInt(local.y / tileSize - 0.5f);
        return new Vector2Int(x, y);
    }

    public bool IsWalkable(Vector2Int g)
    {
        if (walkable == null) return false;
        if (g.x < 0 || g.y < 0 || g.x >= width || g.y >= height) return false;
        return walkable[g.x, g.y];
    }
}