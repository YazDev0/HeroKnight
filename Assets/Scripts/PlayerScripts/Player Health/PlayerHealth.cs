using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 5;
    [SerializeField, Min(0)] private float damageGrace = 0.35f;
    [SerializeField] private Slider healthBar;
    public UnityEvent<int> OnTakeDamage = new UnityEvent<int>();
    public UnityEvent OnDeath = new UnityEvent();
    [SerializeField] private ResultScreen_Functions resultPanel;
    [SerializeField] private GameOverManager gameOverManager;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public float HealthPercent => (float)CurrentHealth / maxHealth;
    public bool IsDead => CurrentHealth == 0;
    private float vulnerableAt;

    private void Awake() => ResetHealth();

    private void Start()
    {
        if (!resultPanel) resultPanel = FindFirstObjectByType<ResultScreen_Functions>();
        if (!gameOverManager) gameOverManager = GameOverManager.Instance;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead || Time.timeScale <= 0 || Time.time < vulnerableAt) return;
        vulnerableAt = Time.time + damageGrace;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        UpdateUI();
        OnTakeDamage?.Invoke(amount);
        if (IsDead) Die();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (healthBar) healthBar.normalizedValue = HealthPercent;
    }

    public void Kill()
    {
        if (IsDead) return;
        CurrentHealth = 0;
        UpdateUI();
        Die();
    }

    private void Die()
    {
        // Disable only this actor. The UI input module must still receive Retry/Home.
        foreach (var behaviour in GetComponents<MonoBehaviour>())
            if (behaviour && behaviour != this) behaviour.enabled = false;
        if (TryGetComponent<Rigidbody2D>(out var body)) body.simulated = false;
        if (TryGetComponent<Animator>(out var animator)) animator.enabled = false;
        if (TryGetComponent<SpriteRenderer>(out var sprite))
            sprite.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);

        OnDeath?.Invoke();
        if (gameOverManager) gameOverManager.TriggerGameOver();
        else if (resultPanel) resultPanel.ShowGameOverScreen();
        else Invoke(nameof(ReloadScene), 2f);
    }

    private void ReloadScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    [ContextMenu("Test Take Damage")]
    public void TestDamage() => TakeDamage(1);

    [ContextMenu("Test Die")]
    public void TestDie() => Kill();

    [ContextMenu("Reset Health")]
    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
        vulnerableAt = 0;
        UpdateUI();
    }
}
