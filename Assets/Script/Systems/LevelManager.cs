
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Roots")]
    public Transform manualRoot;
    public Transform proceduralRoot;
    public GridMap grid;

    [Header("Prefabs (8 tiles)")]
    public GameObject outerCorner;
    public GameObject outerWall;
    public GameObject innerCorner;
    public GameObject innerWall;
    public GameObject pellet;
    public GameObject powerPellet;
    public GameObject tJunction;
    public GameObject ghostGate;
    
    // 0 empty, 1 outerCorner, 2 outerWall, 3 innerCorner, 4 innerWall,
    // 5 pellet, 6 powerPellet, 7 tJunction, 8 ghostGate
    private int[,] demoMap =
    {
        {1,2,2,2,2,2,2,2,2,2,2,2,2,7},
        {2,5,5,5,5,5,5,5,5,5,5,5,5,4},
        {2,5,3,4,4,3,5,3,4,4,4,3,5,4},
        {2,6,4,0,0,4,5,4,0,0,0,4,5,4},
        {2,5,3,4,4,3,5,3,4,4,4,3,5,3},
        {2,5,5,5,5,5,5,5,5,5,5,5,5,5},
        {2,5,3,4,4,3,5,3,3,5,3,4,4,4},
        {2,5,3,4,4,3,5,4,4,5,3,4,4,3},
        {2,5,5,5,5,5,5,4,4,5,5,5,5,4},
        {1,2,2,2,2,1,5,4,3,4,4,3,0,4},
        {0,0,0,0,0,2,5,4,3,4,4,3,0,3},
        {0,0,0,0,0,2,5,4,4,0,0,0,0,0},
        {0,0,0,0,0,2,5,4,4,0,3,4,4,8},
        {2,2,2,2,2,1,5,3,3,0,4,0,0,0},
        {0,0,0,0,0,0,5,0,0,0,4,0,0,0},
    };

    public void Start()
    {
        if (grid == null) grid = this.GetComponent<GridMap>();
        // Delete manual layout
        if (manualRoot != null)
        {
            for (int i = manualRoot.childCount - 1; i >= 0; --i)
                Destroy(manualRoot.GetChild(i).gameObject);
        }
        // Generate
        Generate();
    }

    private void Generate()
    {
        if (proceduralRoot == null) return;

        int qW = demoMap.GetLength(1);
        int qH = demoMap.GetLength(0);
        int width = qW * 2;
        int height = qH * 2;

        if (grid != null)
        {
            grid.width = width;
            grid.height = height;
            grid.walkable = new bool[width, height];
        }

        for (int y = 0; y < height; ++y)
        {
            for (int x = 0; x < width; ++x)
            {
                int val = SampleMirrored(x, y);
                GameObject prefab = PickPrefab(val);
                if (prefab != null)
                {
                    var go = Instantiate(prefab, proceduralRoot);
                    go.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);

                    if (val == 1 || val == 3 || val == 2 || val == 4 || val == 7)
                    {
                        float rot = 0f;
                        if (x >= qW) rot += 180f;
                        if (y >= qH) rot += 180f;
                        go.transform.rotation = Quaternion.Euler(0, 0, rot % 360f);
                    }
                }

                // walkability: walls/gates block, pellets allow
                bool walk = (val == 5 || val == 6); // pellets as paths, expand as needed
                if (grid != null) grid.walkable[x, y] = walk;
            }
        }
    }

    private int SampleMirrored(int x, int y)
    {
        int qW = demoMap.GetLength(1);
        int qH = demoMap.GetLength(0);
        int mx = x < qW ? x : (2 * qW - 1 - x);
        int my = y < qH ? y : (2 * qH - 1 - y);
        return demoMap[my, mx];
    }

    private GameObject PickPrefab(int val)
    {
        switch (val)
        {
            case 1: return outerCorner;
            case 2: return outerWall;
            case 3: return innerCorner;
            case 4: return innerWall;
            case 5: return pellet;
            case 6: return powerPellet;
            case 7: return tJunction;
            case 8: return ghostGate;
            default: return null;
        }
    }
}
