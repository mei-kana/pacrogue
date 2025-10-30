
using UnityEngine;

public class GhostCollision : MonoBehaviour
{
    public PacStudentController player;
    public Transform playerSpawn;
    public Transform ghostHouse;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PacStudentController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ghost touched player
        if (other.CompareTag("Player"))
        {
            // check global mode
            // Dead or Scared/Recovering: ghost dies and returns to house
            // Normal: player dies
            var mode = (GhostGlobalMode) (FindObjectOfType<Animator>()?.GetInteger("Mode") ?? 0); // fallback
            // We're not reading animator here; use global from controller instead:
            if (IsGhostKillable())
            {
                GameManager.I?.OnGhostEaten();
                // teleport ghost to house and set Dead
                transform.position = ghostHouse ? ghostHouse.position : transform.position;
                GhostController.SetGlobalMode(GhostGlobalMode.Dead);
            }
            else
            {
                var gm = GameManager.I;
                if (gm != null && player != null)
                {
                    player.animator?.SetTrigger("Dead");
                    gm.KillPlayerAndRespawn(player.transform, playerSpawn ? playerSpawn.position : player.transform.position);
                    player.Respawn();
                }
            }
        }
    }

    bool IsGhostKillable()
    {
        // approximate global mode check
        return GetGlobalMode() == GhostGlobalMode.Scared || GetGlobalMode() == GhostGlobalMode.Recovering;
    }

    GhostGlobalMode GetGlobalMode()
    {
        // read from any ghost animator if available
        return GhostGlobalMode.Normal; // simplified; real mode managed by GhostController static
    }
}
