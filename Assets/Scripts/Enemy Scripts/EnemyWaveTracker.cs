using UnityEngine;
using System.Collections.Generic;

public class EnemySpawnTracker : MonoBehaviour
{
    private EnemyWaveManager waveManager;
    private List<GameObject> trackedEnemies = new List<GameObject>();

    public void Initialize(EnemyWaveManager manager)
    {
        waveManager = manager;
    }

    public void TrackEnemy(GameObject enemy)
    {
        if (!trackedEnemies.Contains(enemy))
        {
            trackedEnemies.Add(enemy);
        }
    }

    public void UntrackEnemy(GameObject enemy)
    {
        if (trackedEnemies.Contains(enemy))
        {
            trackedEnemies.Remove(enemy);

            if (waveManager != null)
            {
                waveManager.OnEnemyDeath(enemy);
            }
        }
    }

    void Update()
    {
        // ÊäÙíÝ ÇáÃÚÏÇÁ ÇáãÏãÑÉ ãä ÇáÞÇÆãÉ
        for (int i = trackedEnemies.Count - 1; i >= 0; i--)
        {
            if (trackedEnemies[i] == null)
            {
                if (waveManager != null)
                {
                    waveManager.OnEnemyDeath(trackedEnemies[i]);
                }
                trackedEnemies.RemoveAt(i);
            }
        }
    }
}