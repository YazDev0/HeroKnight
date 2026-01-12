using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("UI")]
    [SerializeField] private Slider healthBar;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player took damage: " + amount + " | Current Health: " + currentHealth);
        UpdateUI();

        if (currentHealth <= 0)
            Die();
    }

    private void UpdateUI()
    {
        if (healthBar != null)
            healthBar.value = (float)currentHealth / maxHealth;
    }

    private void Die()
    {
        Debug.Log("Player died!");
        // åäÇ ããßä ÊÖíÝ ÅÚÇÏÉ ÊÍãíá ÇáãÔåÏ Ãæ Game Over
        gameObject.SetActive(false);
    }
}
