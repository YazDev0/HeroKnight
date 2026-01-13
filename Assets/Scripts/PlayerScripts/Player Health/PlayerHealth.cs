using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events; // ⭐ إضافة

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("UI")]
    [SerializeField] private Slider healthBar;

    [Header("Events")] // ⭐ إضافة
    public UnityEvent<int> OnTakeDamage;
    public UnityEvent OnDeath; // حدث عند موت اللاعب

    [Header("References")] // ⭐ إضافة
    [SerializeField] private ResultScreen_Functions resultPanel;
    [SerializeField] private GameOverManager gameOverManager;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();

        // ⭐ البحث التلقائي عن المراجع إذا لم تُعيّن
        FindReferences();
    }

    void FindReferences()
    {
        if (resultPanel == null)
            resultPanel = FindObjectOfType<ResultScreen_Functions>();

        if (gameOverManager == null)
            gameOverManager = FindObjectOfType<GameOverManager>();

        if (resultPanel != null)
            Debug.Log("✅ Found Result Panel");

        if (gameOverManager != null)
            Debug.Log("✅ Found Game Over Manager");
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player took damage: " + amount + " | Current Health: " + currentHealth);

        // ⭐ تفعيل حدث أخذ الضرر
        OnTakeDamage?.Invoke(amount);

        UpdateUI();

        if (currentHealth <= 0)
            Die();
    }

    // ⭐ دالة للشفاء
    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();
        Debug.Log("Player healed: " + amount + " | Current Health: " + currentHealth);
    }

    private void UpdateUI()
    {
        if (healthBar != null)
            healthBar.value = (float)currentHealth / maxHealth;
    }

    private void Die()
    {
        Debug.Log("Player died!");

        // ⭐⭐ تفعيل حدث الموت ⭐⭐
        OnDeath?.Invoke();

        // ⭐⭐ طريقة 1: استخدام GameOverManager إذا موجود
        if (gameOverManager != null)
        {
            gameOverManager.TriggerGameOver();
        }
        // ⭐⭐ طريقة 2: استخدام ResultPanel مباشرة
        else if (resultPanel != null)
        {
            resultPanel.ShowGameOverScreen();
        }
        // ⭐⭐ طريقة 3: إعادة تحميل المشهد (بديل بسيط)
        else
        {
            Debug.LogWarning("No Game Over system found, reloading scene...");
            Invoke("ReloadScene", 2f);
        }

        // تعطيل اللاعب
        DisablePlayer();
    }

    void DisablePlayer()
    {
        // تعطيل المكونات
        MonoBehaviour[] components = GetComponents<MonoBehaviour>();
        foreach (var component in components)
        {
            if (component != this && component.enabled)
            {
                component.enabled = false;
            }
        }

        // تعطيل الفيزياء
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        // تأثيرات بصرية
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        }

        // إخفاء بعد فترة
        Invoke("HidePlayer", 1f);
    }

    void HidePlayer()
    {
        gameObject.SetActive(false);
    }

    void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    // ⭐ اختبار يدوي من الإنسبكتور
    [ContextMenu("Test Take Damage")]
    public void TestDamage()
    {
        TakeDamage(1);
    }

    [ContextMenu("Test Die")]
    public void TestDie()
    {
        Die();
    }

    [ContextMenu("Reset Health")]
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateUI();
        Debug.Log("Health reset to max");
    }

    // ⭐ خاصيات للقراءة فقط
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public float HealthPercent => (float)currentHealth / maxHealth;
}