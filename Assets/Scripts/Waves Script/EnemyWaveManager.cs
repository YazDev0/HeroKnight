using UnityEngine;
using System.Collections.Generic;

public class EnemyWaveManager : MonoBehaviour
{
    [System.Serializable]
    public class EnemyWave
    {
        [Header("👾 Wave Settings")]
        public string waveName = "Wave";
        public int enemyCount = 3;

        [Tooltip("Enemy types in this wave (Prefabs)")]
        public GameObject[] enemyPrefabs;

        [Tooltip("Enemy spawn points")]
        public Transform[] spawnPoints;

        [Header("⚔️ Enemy Power Modifiers")]
        [Tooltip("Health multiplier for enemies")]
        [Range(1f, 5f)] public float healthMultiplier = 1f;

        [Tooltip("Damage multiplier for enemies")]
        [Range(1f, 3f)] public float damageMultiplier = 1f;

        [Tooltip("Speed multiplier for enemies")]
        [Range(1f, 2f)] public float speedMultiplier = 1f;

        [Header("🎯 Behavior Settings")]
        [Tooltip("Player detection range")]
        public float detectionRange = 5f;

        [Tooltip("Attack range")]
        public float attackRange = 1.5f;
    }

    [Header("📋 Wave List")]
    public List<EnemyWave> enemyWaves;

    [Header("⚙️ System Settings")]
    public int currentWave = 0;
    public bool autoStart = true;
    public float timeBetweenWaves = 3f;
    public bool showWinPanelOnComplete = true; // ⭐ إضافة: عرض بانل الفوز

    [Header("🔗 References")]
    public Transform player; // Player reference
    public EnemySpawnTracker spawnTracker; // Tracker script
    public ResultScreen_Functions resultPanel; // ⭐ إضافة: رابط لبانل النتائج

    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool isWaveActive = false;
    private bool allWavesCompleted = false;

    void Start()
    {
        // Auto-find player if not assigned
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        // Find result panel if not assigned
        if (resultPanel == null)
        {
            resultPanel = FindObjectOfType<ResultScreen_Functions>();
            if (resultPanel != null)
                Debug.Log($"✅ Found result panel: {resultPanel.gameObject.name}");
        }

        // Create tracker if not assigned
        if (spawnTracker == null)
        {
            spawnTracker = gameObject.AddComponent<EnemySpawnTracker>();
            spawnTracker.Initialize(this);
        }

        if (autoStart)
        {
            StartCoroutine(StartWaveWithDelay(0, 1f));
        }
    }

    System.Collections.IEnumerator StartWaveWithDelay(int waveIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        StartWave(waveIndex);
    }

    public void StartWave(int waveIndex)
    {
        if (waveIndex >= enemyWaves.Count)
        {
            Debug.Log("🎉 All waves completed!");

            // ⭐⭐ استدعاء بانل الفوز عند اكتمال كل الموجات ⭐⭐
            if (showWinPanelOnComplete && !allWavesCompleted)
            {
                allWavesCompleted = true;
                ShowWinPanel();
            }
            return;
        }

        currentWave = waveIndex;
        EnemyWave wave = enemyWaves[waveIndex];

        Debug.Log($"🚀 Started Wave {waveIndex + 1}: {wave.waveName}");

        // Clean up any remaining enemies
        CleanUpOldEnemies();

        // Spawn wave enemies
        SpawnWaveEnemies(wave);

        isWaveActive = true;
    }

    void SpawnWaveEnemies(EnemyWave wave)
    {
        if (wave.enemyPrefabs.Length == 0 || wave.spawnPoints.Length == 0)
        {
            Debug.LogError("❌ Make sure enemyPrefabs and spawnPoints are filled in the wave!");
            return;
        }

        for (int i = 0; i < wave.enemyCount; i++)
        {
            // Randomly select enemy type and spawn point
            GameObject enemyPrefab = wave.enemyPrefabs[Random.Range(0, wave.enemyPrefabs.Length)];
            Transform spawnPoint = wave.spawnPoints[Random.Range(0, wave.spawnPoints.Length)];

            // Create enemy
            GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            // Configure enemy based on wave settings
            ConfigureEnemyForWave(enemy, wave);

            activeEnemies.Add(enemy);
        }

        Debug.Log($"👾 Spawned {wave.enemyCount} enemies for Wave {currentWave + 1}");
    }

    void ConfigureEnemyForWave(GameObject enemy, EnemyWave wave)
    {
        // 1. Modify EnhancedEnemyState component (if exists)
        EnhancedEnemyState enemyState = enemy.GetComponent<EnhancedEnemyState>();
        if (enemyState != null)
        {
            // You can modify detection and attack ranges here
            Debug.Log($"⚡ Configured enemy for wave: {wave.waveName}");
        }

        // 2. Add tracking script to enemy
        EnemyWaveLink waveLink = enemy.AddComponent<EnemyWaveLink>();
        waveLink.SetWaveManager(this);
    }

    // Called when an enemy dies
    public void OnEnemyDeath(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);

            Debug.Log($"💀 Enemy died. Remaining: {activeEnemies.Count}");

            // Check if wave is completed
            if (activeEnemies.Count == 0 && isWaveActive)
            {
                WaveCompleted();
            }
        }
    }

    void WaveCompleted()
    {
        Debug.Log($"✅ Wave {currentWave + 1} completed!");
        isWaveActive = false;

        // Move to next wave
        if (currentWave + 1 < enemyWaves.Count)
        {
            Invoke("StartNextWave", timeBetweenWaves);
        }
        else
        {
            // ⭐⭐ اكتملت كل الموجات - عرض بانل الفوز ⭐⭐
            if (showWinPanelOnComplete)
            {
                Debug.Log("🏆 All waves completed! Showing win panel...");
                ShowWinPanel();
            }
            else
            {
                Debug.Log("🏆 You won! All waves completed");
            }
        }
    }

    // ⭐⭐ دالة لعرض بانل الفوز ⭐⭐
    void ShowWinPanel()
    {
        if (resultPanel != null)
        {
            Debug.Log("🎊 Calling result panel to show victory screen");

            // استدعاء دالة ShowResultScreen في ResultPanel
            resultPanel.ShowResultScreen();

            // إيقاف اللعبة
            Time.timeScale = 0;
        }
        else
        {
            Debug.LogError("❌ Result panel reference is missing!");

            // بديل: إنشاء بانل فوز بسيط
            CreateSimpleWinPanel();
        }
    }

    // بديل إذا مافيه ResultPanel
    void CreateSimpleWinPanel()
    {
        Debug.Log("⭐ Creating simple win message");

        // يمكنك هنا إنشاء UI بسيط أو عرض رسالة في الكونسول
        // أو تحميل مشهد الفوز
    }

    void StartNextWave()
    {
        currentWave++;
        StartWave(currentWave);
    }

    void CleanUpOldEnemies()
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }
        activeEnemies.Clear();
    }

    // Context menu commands for testing
    [ContextMenu("Start Current Wave")]
    public void StartCurrentWave()
    {
        StartWave(currentWave);
    }

    [ContextMenu("Start Next Wave")]
    public void ForceNextWave()
    {
        if (isWaveActive)
        {
            // Kill all remaining enemies
            foreach (GameObject enemy in activeEnemies.ToArray())
            {
                if (enemy != null)
                {
                    EnemyHealthSystem health = enemy.GetComponent<EnemyHealthSystem>();
                    if (health != null)
                    {
                        health.TakeDamage(999);
                    }
                }
            }
        }
        StartNextWave();
    }

    [ContextMenu("Restart Current Wave")]
    public void RestartCurrentWave()
    {
        CleanUpOldEnemies();
        isWaveActive = false;
        StartWave(currentWave);
    }

    // ⭐⭐ اختبار: عرض بانل الفوز يدوياً ⭐⭐
    [ContextMenu("Test Win Panel")]
    public void TestWinPanel()
    {
        ShowWinPanel();
    }

    void OnGUI()
    {
        // Display wave info for testing
        if (Application.isPlaying)
        {
            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.fontSize = 16;
            style.normal.textColor = Color.white;

            string waveInfo = $"Wave: {currentWave + 1}/{enemyWaves.Count}\n";
            waveInfo += $"Remaining Enemies: {activeEnemies.Count}\n";

            if (allWavesCompleted)
            {
                waveInfo += "🏆 ALL WAVES COMPLETED!";
            }
            else if (currentWave < enemyWaves.Count)
            {
                waveInfo += $"Wave Name: {enemyWaves[currentWave].waveName}";
            }

            GUI.Box(new Rect(10, 10, 250, 80), waveInfo, style);
        }
    }
}