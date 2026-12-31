using UnityEngine;

// Spawned enemies must ignore the player's solid body, but never the sword triggers.
public class PlayerCollisionSetup : MonoBehaviour
{
    private void OnEnable()
    {
        if (CompareTag("Enemy"))
        {
            IgnoreBody(GameObject.FindGameObjectWithTag("Player"));
        }
        else if (CompareTag("Player"))
        {
            foreach (var enemy in GameObject.FindGameObjectsWithTag("Enemy"))
                IgnoreBody(enemy);
        }
    }

    private void IgnoreBody(GameObject other)
    {
        if (!other) return;
        foreach (var body in GetComponents<Collider2D>())
        {
            if (!body.enabled || body.isTrigger) continue;
            foreach (var collider in other.GetComponents<Collider2D>())
                if (collider.enabled && !collider.isTrigger)
                    Physics2D.IgnoreCollision(body, collider);
        }
    }
}
