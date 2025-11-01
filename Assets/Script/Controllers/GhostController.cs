using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GhostController : MonoBehaviour
{
    public static List<GhostController> All = new List<GhostController>();

    public GridMap grid;
    public Transform house; 
    public Transform player; // PacStudent
    public Animator animator;

    [Header("Speeds (tiles/sec)")]
    public float speedNormal = 5.5f;
    public float speedScared = 4.0f;
    public float speedRecovering = 4.5f;
    public float speedDead = 7.0f;

    [Header("Spawn/Grid")]
    public Vector2Int spawnGrid;
    private Vector2Int _gridPos;

    private Vector2Int _dir = Vector2Int.left;
    private Vector2Int _lastDir = Vector2Int.left;
    private Vector3 _fromWorld;
    private Vector3 _toWorld;
    private float _t;

    private static GhostGlobalMode _globalMode = GhostGlobalMode.Normal;

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Start()
    {
        if (grid == null) grid = FindFirstObjectByType<GridMap>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.transform;

        _gridPos = grid.WorldToGrid(transform.position);
        SnapToCenter();

        GameManager.OnScaredStart += HandleScaredStart;
        GameManager.OnScaredEnd += HandleScaredEnd;
    }

    void OnDestroy()
    {
        GameManager.OnScaredStart -= HandleScaredStart;
        GameManager.OnScaredEnd -= HandleScaredEnd;
    }

    void Update()
    {
        float spd = GetSpeedForMode(_globalMode);

        if (_t >= 1f)
        {
            _gridPos = grid.WorldToGrid(transform.position);

            Vector2Int chosen = ChooseDirection();
            if (chosen != Vector2Int.zero)
            {
                _lastDir = _dir;
                _dir = chosen;
                _fromWorld = grid.GridToWorld(_gridPos);
                _toWorld = grid.GridToWorld(_gridPos + _dir);
                _t = 0f;
            }
            else
            {
                _dir = Vector2Int.zero;
            }
        }

        if (_dir != Vector2Int.zero)
        {
            _t += Time.deltaTime * spd;
            transform.position = Vector3.Lerp(_fromWorld, _toWorld, Mathf.Clamp01(_t));
        }

        if (animator) animator.SetInteger("Mode", (int)_globalMode);
    }

    Vector2Int ChooseDirection()
    {
        List<Vector2Int> options = new List<Vector2Int>();
        Vector2Int[] dirs = new[] { Vector2Int.up, Vector2Int.left, Vector2Int.down, Vector2Int.right };

        foreach (var d in dirs)
        {
            if (d == -_lastDir) continue; // avoid immediate reverse
            if (grid.IsWalkable(_gridPos + d)) options.Add(d);
        }

        if (options.Count == 0)
        {
            // allow reverse if stuck
            Vector2Int back = -_lastDir;
            if (grid.IsWalkable(_gridPos + back)) options.Add(back);
        }

        if (options.Count == 0) return Vector2Int.zero;

        // targeting
        Vector2Int target = _globalMode == GhostGlobalMode.Dead
            ? grid.WorldToGrid(house ? house.position : transform.position)
            : grid.WorldToGrid(player ? player.position : transform.position);

        // In Scared
        float bestScore = (_globalMode == GhostGlobalMode.Scared) ? float.MinValue : float.MaxValue;
        Vector2Int bestDir = options[0];

        foreach (var d in options)
        {
            Vector2Int next = _gridPos + d;
            float dist = Mathf.Abs(target.x - next.x) + Mathf.Abs(target.y - next.y); // Manhattan

            if (_globalMode == GhostGlobalMode.Scared)
            {
                if (dist > bestScore) { bestScore = dist; bestDir = d; }
            }
            else
            {
                if (dist < bestScore) { bestScore = dist; bestDir = d; }
            }
        }
        return bestDir;
    }

    float GetSpeedForMode(GhostGlobalMode mode)
    {
        switch (mode)
        {
            case GhostGlobalMode.Scared: return speedScared;
            case GhostGlobalMode.Recovering: return speedRecovering;
            case GhostGlobalMode.Dead: return speedDead;
            default: return speedNormal;
        }
    }

    void SnapToCenter()
    {
        transform.position = grid.GridToWorld(_gridPos);
        _t = 1f;
    }

    void HandleScaredStart(float scared, float recovering)
    {
        if (_globalMode != GhostGlobalMode.Dead)
            SetMode(GhostGlobalMode.Scared);
    }
    void HandleScaredEnd()
    {
        if (_globalMode != GhostGlobalMode.Dead)
            SetMode(GhostGlobalMode.Normal);
    }

    public static void SetGlobalMode(GhostGlobalMode mode)
    {
        _globalMode = mode;
    }

    public static void ResetAllToHouse()
    {
        foreach (var g in All)
        {
            if (g == null) continue;
            g._gridPos = g.spawnGrid;
            g.SnapToCenter();
            g._dir = Vector2Int.zero;
            g._lastDir = Vector2Int.left;
            g.SetMode(GhostGlobalMode.Normal);
        }
    }

    public void SetMode(GhostGlobalMode mode)
    {
        if (animator) animator.SetInteger("Mode", (int)mode);
    }

    public void KillToHouse()
    {
        SetGlobalMode(GhostGlobalMode.Dead);
    }
}
