using UnityEngine;

public class EnemyWaveLink : MonoBehaviour
{
    private EnemyWaveManager waveManager;
    private bool isDead = false;

    public void SetWaveManager(EnemyWaveManager manager)
    {
        waveManager = manager;

        // ÑÈØ ÍÏË ÇáãæÊ ãä EnemyHealthSystem
        EnemyHealthSystem healthSystem = GetComponent<EnemyHealthSystem>();
        if (healthSystem != null)
        {
            // äÑÇŞÈ ÕÍÉ ÇáÚÏæ
            StartCoroutine(MonitorHealth(healthSystem));
        }

        // Ãæ ÑÈØ ãä EnhancedEnemyState ÅĞÇ ßÇä íÍÊæí Úáì ÍÏË ÇáãæÊ
        EnhancedEnemyState enemyState = GetComponent<EnhancedEnemyState>();
        if (enemyState != null)
        {
            // íãßä ÅÖÇİÉ ÍÏË åäÇ ÅĞÇ ßÇä ãæÌæÏÇğ
        }
    }

    System.Collections.IEnumerator MonitorHealth(EnemyHealthSystem healthSystem)
    {
        // äÑÇŞÈ ÇáÚÏæ ÍÊì íãæÊ
        while (healthSystem != null && gameObject != null)
        {
            // åäÇ íãßääÇ ÅÖÇİÉ ØÑŞ ááßÔİ Úä ÇáãæÊ
            // ÓäÚÊãÏ Úáì OnDisable ááÊÈÓíØ
            yield return new WaitForSeconds(0.2f);
        }

        // ÅĞÇ ÎÑÌäÇ ãä ÇááæÈ¡ ÇáÚÏæ ŞÏ ãÇÊ
        if (!isDead && waveManager != null)
        {
            isDead = true;
            waveManager.OnEnemyDeath(gameObject);
        }
    }

    void OnDisable()
    {
        // ÚäÏãÇ íÊã ÊÚØíá Ãæ ÊÏãíÑ ÇáÚÏæ
        if (!isDead && waveManager != null && gameObject != null)
        {
            isDead = true;
            waveManager.OnEnemyDeath(gameObject);
        }
    }

    void OnDestroy()
    {
        if (!isDead && waveManager != null && gameObject != null)
        {
            isDead = true;
            waveManager.OnEnemyDeath(gameObject);
        }
    }
}