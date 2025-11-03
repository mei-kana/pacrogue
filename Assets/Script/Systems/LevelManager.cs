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

    /*
     * 0 - Empty (Can either be a background sprite or no sprite)
       1 - Outside corner (double lined corner piece in original game)
       2 - Outside wall (double line in original game)
       3 - Inside corner (single lined corner piece in original game)
       4 - Inside wall (single line in original game)
       5 - An empty space with a Standard pellet (see Visual Assets above)
       6 - An empty space with a Power pellet (see Visual Assets above)
       7 - A t junction piece for connecting with adjoining regions
       8 - Ghost exit wall (pink line in original game)
     */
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

    void Start()
    {
        if (grid == null) grid = FindObjectOfType<GridMap>();

        if (manualRoot != null)
        {
            for (int i = manualRoot.childCount - 1; i >= 0; --i)
                Destroy(manualRoot.GetChild(i).gameObject);
        }

        Generate();
    }

    void Generate()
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
        GameObject[,] placed = new GameObject[width, height];

        for (int y = 0; y < height; ++y)
        {
            for (int x = 0; x < width; ++x)
            {
                int val = SampleMirrored(x, y);
                var prefab = PickPrefab(val);
                if (prefab == null) continue;

                var go = Instantiate(prefab, proceduralRoot);
                BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
                if (bc != null) bc.enabled = true;
                go.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                placed[x, y] = go;

                bool walk = (val == 5 || val == 6);
                if (grid != null) grid.walkable[x, y] = walk;
            }
        }

        for (int y = 0; y < height; ++y)
        {
            for (int x = 0; x < width; ++x)
            {
                int val = SampleMirrored(x, y);
                var go = placed[x, y];
                if (go == null) continue;

                if (IsDirectional(val))
                {

                    bool n = IsWall(SampleOrDefault(x, y + 1));
                    bool e = IsWall(SampleOrDefault(x + 1, y));
                    bool s = IsWall(SampleOrDefault(x, y - 1));
                    bool w = IsWall(SampleOrDefault(x - 1, y));

                    float rot = ComputeRotationDegrees(val, n, e, s, w);
                    go.transform.rotation = Quaternion.Euler(0, 0, rot);
                }
            }
        }
    }



    bool IsDirectional(int val)
    {

        return val == 1 || val == 2 || val == 3 || val == 4 || val == 7 || val == 8;
    }

    bool IsWall(int val)
    {
        // 
        return val == 1 || val == 2 || val == 3 || val == 4 || val == 7 || val == 8;
    }

    bool IsPath(int val)
    {
        return val == 5 || val == 6;
    }

    int SampleOrDefault(int x, int y)
    {
        int qW = demoMap.GetLength(1);
        int qH = demoMap.GetLength(0);
        int width = qW * 2;
        int height = qH * 2;
        if (x < 0 || y < 0 || x >= width || y >= height) return 0;
        return SampleMirrored(x, y);
    }

    float ComputeRotationDegrees(int val, bool n, bool e, bool s, bool w)
    {

        if (val == 2 || val == 4)
        {

            if (w && e) return 0f;        
            if (n && s) return 90f;        
            if (w || e) return 0f;
            if (n || s) return 90f;
            return 0f;
        }


        if (val == 1 || val == 3)
        {

            if (e && n) return 0f;         
            if (n && w) return 90f;         
            if (w && s) return 180f;        
            if (s && e) return 270f;        

            if (e && s) return 270f;
            if (w && n) return 90f;
            if (e) return 0f;
            if (n) return 0f;
            if (w) return 180f;
            if (s) return 180f;
            return 0f;
        }


        if (val == 7)
        {
            int wallCount = (n?1:0) + (e?1:0) + (s?1:0) + (w?1:0);
            if (wallCount >= 3)
            {
                if (!n) return 90f;    
                if (!e) return 180f;   
                if (!s) return 0f;     
                if (!w) return 270f;   
            }
            if (!n) return 90f;
            if (!e) return 180f;
            if (!s) return 0f;
            if (!w) return 270f;
            return 0f;
        }
        
        if (val == 8)
        {
            if ((w && e) && !(n && s)) return 0f;
            if ((n && s) && !(w && e)) return 90f;
            if ((w && e) && (n && s)) return 0f;
            int horiz = (w?1:0) + (e?1:0);
            int vert  = (n?1:0) + (s?1:0);
            return (vert > horiz) ? 90f : 0f;
        }

        return 0f;
    }
    
    int SampleMirrored(int x, int y)
    {
        int qW = demoMap.GetLength(1);
        int qH = demoMap.GetLength(0);
        int mx = x < qW ? x : (2 * qW - 1 - x);
        int my = y < qH ? y : (2 * qH - 1 - y);
        return demoMap[my, mx];
    }

    GameObject PickPrefab(int val)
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