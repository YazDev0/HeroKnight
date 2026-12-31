using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField] private EnhancedEnemyState enemyState;
    [SerializeField] private GameObject healthBar;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0 || (enemyState &&
        enemyState.currentState == EnhancedEnemyState.EnemyState.Death);

    private void Awake()
    {
        if (!enemyState) enemyState = GetComponent<EnhancedEnemyState>();
        SetStartingHealth(1f);
    }

    public void SetStartingHealth(float multiplier)
    {
        maxHealth = Mathf.Max(1, Mathf.RoundToInt(maxHealth * Mathf.Max(1f, multiplier)));
        CurrentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        UpdateHealthBar();

        if (CurrentHealth > 0)
        {
            if (enemyState) enemyState.TakeHit();
        }
        else if (enemyState) enemyState.Die();
        else Destroy(gameObject);
    }

    private void UpdateHealthBar()
    {
        if (!healthBar) return;
        Vector3 scale = healthBar.transform.localScale;
        scale.x = (float)CurrentHealth / maxHealth;
        healthBar.transform.localScale = scale;
    }
}
