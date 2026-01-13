using UnityEngine;

public class PlayerCollisionSetup : MonoBehaviour
{
    [Header("Tag")]
    [SerializeField] private string enemyTag = "Enemy"; // ÊÇŞ ÇáÃÚÏÇÁ

    private void Awake()
    {
        Collider2D playerCollider = GetComponent<Collider2D>();

        // ÊÌÇåá ÇáÊÕÇÏã ãÚ ßá ÇáÃÚÏÇÁ İí ÇáãÔåÏ
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag(enemyTag))
        {
            Collider2D enemyCollider = enemy.GetComponent<Collider2D>();
            if (enemyCollider != null)
            {
                Physics2D.IgnoreCollision(playerCollider, enemyCollider, true);
            }
        }
    }
}
