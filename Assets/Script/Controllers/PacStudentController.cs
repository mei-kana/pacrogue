using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PacStudentController : MonoBehaviour
{
    public float speed = 6f; // tiles per second
    public GridMap grid;
    public Animator animator;
    public AudioSource moveSfx;

    public Vector2Int spawnGrid = new Vector2Int(14, 11);

    private Vector2Int _gridPos;
    private Vector2Int _dir = Vector2Int.zero;
    private Vector2Int _nextDir = Vector2Int.zero;
    private Vector3 _fromWorld;
    private Vector3 _toWorld;
    private float _t; // 0→1 interpolation

    void Start()
    {
        if (grid == null) grid = FindObjectOfType<GridMap>();
        _gridPos = grid.WorldToGrid(transform.position);
        SnapToCenter();
    }

    void Update()
    {
        ReadInput();

        // If we are at a tile center (arrived at target), decide turning
        if (_t >= 1f || _dir == Vector2Int.zero)
        {
            _gridPos = grid.WorldToGrid(transform.position);

            // try apply queued turn first
            if (_nextDir != Vector2Int.zero && CanGo(_gridPos + _nextDir))
                _dir = _nextDir;

            // if current dir blocked, stop or try nextDir as fallback
            if (_dir == Vector2Int.zero || !CanGo(_gridPos + _dir))
            {
                if (_nextDir != Vector2Int.zero && CanGo(_gridPos + _nextDir))
                    _dir = _nextDir;
                else
                    _dir = Vector2Int.zero;
            }

            if (_dir != Vector2Int.zero)
            {
                _fromWorld = grid.GridToWorld(_gridPos);
                _toWorld = grid.GridToWorld(_gridPos + _dir);
                _t = 0f;
            }
        }

        // move by Lerp (frame-rate independent)
        if (_dir != Vector2Int.zero)
        {
            _t += Time.deltaTime * speed;
            transform.position = Vector3.Lerp(_fromWorld, _toWorld, Mathf.Clamp01(_t));

            if (_t >= 1f)
            {
                // prepare next segment
                _gridPos += _dir;
                _fromWorld = _toWorld;

                // auto-continue if possible
//                if (CanGo(_gridPos + _dir))
//                {
 //                   _toWorld = grid.GridToWorld(_gridPos + _dir);
 //                   _t = 0f;
 //               }
            }
        }

        // update animator
        if (animator)
        {
            animator.SetBool("IsMoving", _dir != Vector2Int.zero);
            animator.SetFloat("MoveX", _dir.x);
            animator.SetFloat("MoveY", _dir.y);
        }
    }

    void ReadInput()
    {
        if (Input.GetKey(KeyCode.W)) _nextDir = Vector2Int.up;
        else if (Input.GetKey(KeyCode.S)) _nextDir = Vector2Int.down;
        else if (Input.GetKey(KeyCode.A)) _nextDir = Vector2Int.left;
        else if (Input.GetKey(KeyCode.D)) _nextDir = Vector2Int.right;
    }

    bool CanGo(Vector2Int target)
    {
        return grid != null && grid.IsWalkable(target);
    }

    void SnapToCenter()
    {
        transform.position = grid.GridToWorld(_gridPos);
        _t = 1f;
    }

    public void Respawn()
    {
        _gridPos = spawnGrid;
        SnapToCenter();
        _dir = Vector2Int.zero;
        _nextDir = Vector2Int.zero;
        if (animator) animator.ResetTrigger("Dead");
    }
}
