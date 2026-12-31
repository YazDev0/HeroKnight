using UnityEngine;
using UnityEngine.Events;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }
    public PlayerHealth playerHealth;
    public ResultScreen_Functions resultPanel;
    public UnityEvent onGameOver = new UnityEvent();
    public UnityEvent onVictory = new UnityEvent();
    public bool autoSetup = true;

    private bool finished;

    private void Awake() => Instance = this;

    private void Start()
    {
        if (!autoSetup) return;
        if (!playerHealth) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (!resultPanel) resultPanel = FindFirstObjectByType<ResultScreen_Functions>();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool IsGameActive() => !finished;

    public void TriggerGameOver()
    {
        if (finished) return;
        finished = true;
        if (resultPanel) resultPanel.ShowGameOverScreen();
        onGameOver?.Invoke();
    }

    public void TriggerVictory()
    {
        if (finished || (playerHealth && playerHealth.IsDead)) return;
        finished = true;
        if (resultPanel) resultPanel.ShowVictoryScreen();
        onVictory?.Invoke();
    }

    [ContextMenu("Test Game Over")]
    public void TestGameOverManual()
    {
        if (playerHealth) playerHealth.Kill();
        else TriggerGameOver();
    }

    [ContextMenu("Test Victory")]
    public void TestVictoryManual() => TriggerVictory();
}
