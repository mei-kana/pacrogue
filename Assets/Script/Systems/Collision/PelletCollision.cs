
using UnityEngine;

public class PelletCollision : MonoBehaviour
{
    public bool isPower = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("OnTriggerEnter:" + other.gameObject.tag);
        if (!other.CompareTag("Player")) return;

        if (isPower)
            GameManager.I?.OnPowerPelletEaten();
        else
            GameManager.I?.OnPelletEaten();

        Destroy(gameObject);
    }
}
