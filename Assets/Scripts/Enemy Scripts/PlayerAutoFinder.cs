using UnityEngine;

public class PlayerAutoFinder : MonoBehaviour
{
    [Header("Search Settings")]
    public float searchInterval = 0.5f;

    private EnhancedEnemyState enemyState;
    private Transform playerTransform;

    void Start()
    {
        enemyState = GetComponent<EnhancedEnemyState>();

        if (enemyState == null)
        {
            Debug.LogError("EnhancedEnemyState not found!");
            return;
        }

        // ابدأ البحث عن اللاعب
        StartCoroutine(FindPlayerRoutine());
    }

    System.Collections.IEnumerator FindPlayerRoutine()
    {
        while (true)
        {
            FindPlayer();
            yield return new WaitForSeconds(searchInterval);
        }
    }

    void FindPlayer()
    {
        if (playerTransform == null)
        {
            // البحث بالـTag (الأفضل)
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                playerTransform = playerObj.transform;

                // تمرير اللاعب للـEnhancedEnemyState
                if (enemyState != null)
                {
                    // استخدام Reflection لتعيين player
                    System.Reflection.FieldInfo playerField =
                        typeof(EnhancedEnemyState).GetField("player",
                            System.Reflection.BindingFlags.NonPublic |
                            System.Reflection.BindingFlags.Instance);

                    if (playerField != null)
                    {
                        playerField.SetValue(enemyState, playerTransform);
                        Debug.Log($"✅ Player found and assigned to {gameObject.name}");
                    }
                }
            }
        }
    }
}