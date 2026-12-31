using UnityEngine;

[DisallowMultipleComponent]
public class EnemyWaveLink : MonoBehaviour
{
    private EnemyWaveManager waveManager;

    public void SetWaveManager(EnemyWaveManager manager) => waveManager = manager;

    public void NotifyDeath()
    {
        if (!waveManager) return;
        var manager = waveManager;
        waveManager = null;
        manager.OnEnemyDeath(gameObject);
    }
}
