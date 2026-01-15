using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    [SerializeField] private EnhancedEnemyState enemyState;
    [SerializeField] private GameObject healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        if (enemyState == null) enemyState = GetComponent<EnhancedEnemyState>();
    }

    public void TakeDamage(int amount)
    {
        if (enemyState.currentState == EnhancedEnemyState.EnemyState.Death) return;

        currentHealth -= amount;

        if (enemyState != null)
            enemyState.TakeHit();

        UpdateHealthBar();

        Debug.Log($"{gameObject.name} took {amount} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            float healthPercent = (float)currentHealth / maxHealth;
            healthBar.transform.localScale = new Vector3(healthPercent, 1, 1);
        }
    }

    void Die()
    {
        if (enemyState != null)
            enemyState.Die();
        else
            Destroy(gameObject);
    }
}