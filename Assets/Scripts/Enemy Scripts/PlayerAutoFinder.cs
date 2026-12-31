using UnityEngine;

[RequireComponent(typeof(EnhancedEnemyState))]
public class PlayerAutoFinder : MonoBehaviour
{
    [Min(0.1f)] public float searchInterval = 0.5f;
    private EnhancedEnemyState state;

    private void Start()
    {
        state = GetComponent<EnhancedEnemyState>();
        InvokeRepeating(nameof(FindPlayer), 0, Mathf.Max(0.1f, searchInterval));
    }

    private void FindPlayer()
    {
        if (state.HasPlayer || state.currentState == EnhancedEnemyState.EnemyState.Death) return;
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player) state.SetPlayer(player.transform);
    }
}
