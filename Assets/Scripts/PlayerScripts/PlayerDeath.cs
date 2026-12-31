using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerDeath : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Spike")) return;
        foreach (var body in GetComponents<Collider2D>())
        {
            if (body.enabled && !body.isTrigger && body.IsTouching(other))
            {
                GetComponent<PlayerHealth>().Kill();
                return;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike")) GetComponent<PlayerHealth>().Kill();
    }
}
