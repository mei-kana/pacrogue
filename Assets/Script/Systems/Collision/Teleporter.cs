
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Transform pairedExit;
    public Vector2 offset = Vector2.zero; // apply after teleport
    public bool maintainY = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (pairedExit == null) return;

        if (other.CompareTag("Player") || other.CompareTag("Ghost"))
        {
            Vector3 pos = pairedExit.position + (Vector3)offset;
            if (maintainY) pos.y = other.transform.position.y;
            other.transform.position = pos;
        }
    }
}
