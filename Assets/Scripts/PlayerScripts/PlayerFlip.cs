using UnityEngine;

public class PlayerCollisionSetup : MonoBehaviour
{
    [Header("Layers")]
    [SerializeField] private int playerLayer = 6; // ÑŞã Layer Player
    [SerializeField] private int enemyLayer = 7;  // ÑŞã Layer Enemy

    private void Awake()
    {
        // ãäÚ ÇáÊÕÇÏã Èíä ÇááÇÚÈ æÇáÚÏæ
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);
    }
}
