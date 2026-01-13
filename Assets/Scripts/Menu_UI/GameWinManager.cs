using UnityEngine;
using UnityEngine.Events;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("References")]
    public PlayerHealth playerHealth;
    public ResultScreen_Functions resultPanel;

    [Header("Events")]
    public UnityEvent onGameOver;
    public UnityEvent onVictory;

    [Header("Settings")]
    public bool autoSetup = true;

    private bool isGameOver = false;
    private bool isVictory = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        if (autoSetup)
        {
            SetupGameOverSystem();
        }
    }

    void SetupGameOverSystem()
    {
        // البحث عن المكونات إذا لم تُعيّن
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
            if (playerHealth != null)
            {
                Debug.Log("✅ Found PlayerHealth: " + playerHealth.gameObject.name);
            }
        }

        if (resultPanel == null)
        {
            resultPanel = FindObjectOfType<ResultScreen_Functions>();
            if (resultPanel != null)
            {
                Debug.Log("✅ Found ResultPanel: " + resultPanel.gameObject.name);
            }
        }

        // ربط حدث موت اللاعب
        if (playerHealth != null)
        {
            // تفعيل الاشتراك في حدث الموت
            playerHealth.OnDeath.AddListener(OnPlayerDeathReceived);
            Debug.Log("✅ Connected to PlayerHealth death event");
        }
        else
        {
            Debug.LogError("❌ PlayerHealth not found! Game Over system won't work.");
        }

        // ربط أحداث WaveManager (للفوز)
        EnemyWaveManager waveManager = FindObjectOfType<EnemyWaveManager>();
        if (waveManager != null && resultPanel != null)
        {
            waveManager.resultPanel = resultPanel;
            Debug.Log("✅ Connected WaveManager to ResultPanel");
        }
    }

    // ⭐⭐ تستدعى من PlayerHealth.OnDeath ⭐⭐
    void OnPlayerDeathReceived()
    {
        if (isGameOver || isVictory) return;

        TriggerGameOver();
    }

    public void TriggerGameOver()
    {
        if (isGameOver || isVictory) return;

        isGameOver = true;
        onGameOver?.Invoke();

        Debug.Log("💀 GAME OVER - Player died");

        if (resultPanel != null)
        {
            resultPanel.ShowGameOverScreen();
        }
        else
        {
            Debug.LogError("❌ ResultPanel is missing!");
        }

        // تعطيل المدخلات والتحكم
        DisableGameInput();
    }

    public void TriggerVictory()
    {
        if (isGameOver || isVictory) return;

        isVictory = true;
        onVictory?.Invoke();

        Debug.Log("🏆 VICTORY - Level completed");

        if (resultPanel != null)
        {
            resultPanel.ShowVictoryScreen();
        }
    }

    void DisableGameInput()
    {
        // تعطيل المدخلات
        MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
        foreach (var script in allScripts)
        {
            // تعطيل scripts التحكم
            if (script.GetType().Name.Contains("Controller") ||
                script.GetType().Name.Contains("Movement") ||
                script.GetType().Name.Contains("Input"))
            {
                script.enabled = false;
            }
        }

        // إيقاف الوقت
        Time.timeScale = 0f;
    }

    public bool IsGameActive()
    {
        return !isGameOver && !isVictory;
    }

    // اختبار يدوي
    [ContextMenu("Test Game Over")]
    public void TestGameOverManual()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(playerHealth.MaxHealth); // قتل اللاعب فوراً
        }
        else
        {
            TriggerGameOver();
        }
    }

    [ContextMenu("Test Victory")]
    public void TestVictoryManual()
    {
        TriggerVictory();
    }
}