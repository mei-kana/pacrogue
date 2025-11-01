using UnityEngine;

public class CherryController : MonoBehaviour
{
    [Header("Spawn")]
    public GameObject cherryPrefab;
    public Transform spawnRoot;
    public float spawnInterval = 5f;

    [Header("Motion")]
    public float travelDuration = 6f; // seconds to traverse screen center horizontally
    public float yGrid = 14f;
    public float xLeft = -16f;
    public float xRight = 16f;

    private float _timer;

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= spawnInterval)
        {
            _timer = 0f;
            SpawnCherry();
        }
    }

    void SpawnCherry()
    {
        if (cherryPrefab == null) return;
        Vector3 start = new Vector3(xLeft, yGrid, 0f);
        var go = Instantiate(cherryPrefab, start, Quaternion.identity, spawnRoot);
        var mover = go.AddComponent<CherryMover>();
        mover.xLeft = xLeft;
        mover.xRight = xRight;
        mover.y = yGrid;
        mover.duration = travelDuration;
    }
}

public class CherryMover : MonoBehaviour
{
    public float xLeft, xRight, y, duration;
    private float _t;

    void Update()
    {
        _t += Time.deltaTime / Mathf.Max(0.001f, duration);
        float x = Mathf.Lerp(xLeft, xRight, _t);
        transform.position = new Vector3(x, y, 0f);
        if (_t >= 1f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.I?.OnCherryEaten();
            Destroy(gameObject);
        }
    }
}