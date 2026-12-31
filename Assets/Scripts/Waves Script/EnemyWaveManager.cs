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
    [Min(0)] public float timeBetweenWaves = 3f;
    [Min(0)] public float spawnInterval = 0.45f;
    public bool showWinPanelOnComplete = true; // ⭐ إضافة: عرض بانل الفوز

    [Header("🔗 References")]
    public Transform player; // Player reference
    public EnemySpawnTracker spawnTracker; // Tracker script
    public ResultScreen_Functions resultPanel; // ⭐ إضافة: رابط لبانل النتائج

    private int pending;
    private int nextPoint;
    private float spawnAt;
    private bool isWaveActive;
    private bool allWavesCompleted;
    private GameOverManager gameOver;

    public int RemainingEnemies => pending + (spawnTracker ? spawnTracker.Count : 0);

    private void Awake()
    {
        if (!spawnTracker) spawnTracker = gameObject.AddComponent<EnemySpawnTracker>();
    }

    private void Start()
    {
        if (!player)
        {
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero) player = hero.transform;
        }
        if (!resultPanel) resultPanel = FindFirstObjectByType<ResultScreen_Functions>();
        gameOver = GameOverManager.Instance;
        if (autoStart) Invoke(nameof(StartCurrentWave), 1f);
    }

    public void StartWave(int waveIndex)
    {
        if (enemyWaves == null || waveIndex < 0 || waveIndex >= enemyWaves.Count) return;
        EnemyWave wave = enemyWaves[waveIndex];
        if (wave == null || wave.enemyCount < 0 || (wave.enemyCount > 0 && !IsConfigured(wave)))
        {
            Debug.LogError($"Wave {waveIndex + 1} needs valid spawn points and enemy prefabs.", this);
            return;
        }

        CancelInvoke();
        spawnTracker.ClearWave();
        currentWave = waveIndex;
        allWavesCompleted = false;
        isWaveActive = true;
        pending = wave.enemyCount;
        nextPoint = pending > 0 ? Random.Range(0, wave.spawnPoints.Length) : 0;
        spawnAt = Time.time;
    }

    private static bool IsConfigured(EnemyWave wave)
    {
        if (wave.enemyPrefabs == null || wave.enemyPrefabs.Length == 0 ||
            wave.spawnPoints == null || wave.spawnPoints.Length == 0) return false;
        foreach (var point in wave.spawnPoints)
            if (!point) return false;
        foreach (var prefab in wave.enemyPrefabs)
            if (!prefab || !prefab.activeSelf || !prefab.GetComponent<EnemyHealthSystem>()
                || !prefab.GetComponent<EnhancedEnemyState>()) return false;
        return true;
    }

    private void Update()
    {
        if (!isWaveActive || Time.timeScale <= 0 || (gameOver && !gameOver.IsGameActive())) return;

        // Alternate entrances. Do not finish during a gap between spawns.
        while (pending > 0 && Time.time >= spawnAt)
        {
            Spawn(enemyWaves[currentWave]);
            pending--;
            spawnAt = Time.time + spawnInterval;
        }
        spawnTracker.RemoveDestroyed();
        if (RemainingEnemies != 0) return;

        isWaveActive = false;
        if (currentWave + 1 < enemyWaves.Count)
            Invoke(nameof(ForceNextWave), timeBetweenWaves);
        else
            CompleteLevel();
    }

    private void Spawn(EnemyWave wave)
    {
        GameObject prefab = wave.enemyPrefabs[Random.Range(0, wave.enemyPrefabs.Length)];
        Transform point = wave.spawnPoints[nextPoint];
        nextPoint = (nextPoint + 1) % wave.spawnPoints.Length;
        var enemy = Instantiate(prefab, point.position, Quaternion.identity);
        enemy.GetComponent<EnhancedEnemyState>().Configure(player, wave);
        enemy.GetComponent<EnemyHealthSystem>().SetStartingHealth(wave.healthMultiplier);
        if (!enemy.TryGetComponent<EnemyWaveLink>(out var link))
            link = enemy.AddComponent<EnemyWaveLink>();
        link.SetWaveManager(this);
        spawnTracker.TrackEnemy(enemy);
    }

    public void OnEnemyDeath(GameObject enemy) => spawnTracker.UntrackEnemy(enemy);

    private void CompleteLevel()
    {
        if (allWavesCompleted) return;
        allWavesCompleted = true;
        if (!showWinPanelOnComplete) return;
        if (gameOver) gameOver.TriggerVictory();
        else if (resultPanel) resultPanel.ShowVictoryScreen();
    }

    [ContextMenu("Start Current Wave")]
    public void StartCurrentWave() => StartWave(currentWave);

    [ContextMenu("Start Next Wave")]
    public void ForceNextWave()
    {
        if (currentWave + 1 < enemyWaves.Count) StartWave(currentWave + 1);
        else
        {
            CancelInvoke();
            isWaveActive = false;
            pending = 0;
            spawnTracker.ClearWave();
            CompleteLevel();
        }
    }

    [ContextMenu("Restart Current Wave")]
    public void RestartCurrentWave() => StartCurrentWave();

    [ContextMenu("Test Win Panel")]
    public void TestWinPanel()
    {
        if (resultPanel) resultPanel.ShowVictoryScreen();
    }

    private void OnGUI()
    {
        if (enemyWaves == null || currentWave < 0 || currentWave >= enemyWaves.Count) return;
        string label = allWavesCompleted ? "ALL WAVES COMPLETED!" : enemyWaves[currentWave].waveName;
        GUI.Box(new Rect(10, 10, 250, 80),
            $"Wave: {currentWave + 1}/{enemyWaves.Count}\nRemaining Enemies: {RemainingEnemies}\n{label}");
    }
}
