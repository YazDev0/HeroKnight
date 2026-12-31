using System.Collections.Generic;
using UnityEngine;

// The manager owns the only live set. A disabled enemy is still alive.
public class EnemySpawnTracker : MonoBehaviour
{
    private readonly HashSet<GameObject> enemies = new HashSet<GameObject>();
    public int Count => enemies.Count;
    public void TrackEnemy(GameObject enemy) => enemies.Add(enemy);
    public bool UntrackEnemy(GameObject enemy) => enemies.Remove(enemy);
    public void RemoveDestroyed() => enemies.RemoveWhere(enemy => !enemy);

    public void ClearWave()
    {
        foreach (var enemy in enemies)
        {
            if (!enemy) continue;
            enemy.SetActive(false);
            Destroy(enemy);
        }
        enemies.Clear();
    }
}
