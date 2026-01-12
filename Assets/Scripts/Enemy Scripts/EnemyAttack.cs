using UnityEngine;

public class AttackPointController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform enemy; // العدو الرئيسي
    [SerializeField] private SpriteRenderer enemySprite;

    [Header("Attack Point Settings")]
    [SerializeField] private float offsetX = 0.5f; // المسافة من مركز العدو
    [SerializeField] private float offsetY = 0f;   // الارتفاع عن الأرض
    [SerializeField] private float attackRadius = 0.3f; // نصف قطر الهجوم

    [Header("Visualization")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color attackPointColor = Color.magenta;

    void Update()
    {
        UpdateAttackPointPosition();
    }

    void UpdateAttackPointPosition()
    {
        if (enemy == null) return;

        // تحديد إذا كان العدو يواجه اليمين أم اليسار
        bool isFacingRight = true;

        if (enemySprite != null)
        {
            isFacingRight = !enemySprite.flipX;
        }
        else
        {
            isFacingRight = enemy.localScale.x > 0;
        }

        // حساب الموقع الجديد
        Vector3 newPosition = Vector3.zero;
        newPosition.x = isFacingRight ? offsetX : -offsetX;
        newPosition.y = offsetY;

        // تطبيق الموقع
        transform.localPosition = newPosition;
    }

    // دالة لتطبيق الضرر (تستدعى من حدث الأنيميشن)
    public void ApplyDamage()
    {
        Debug.Log("🔪 تطبيق الضرر من AttackPoint");

        // الكشف عن اللاعب في نطاق الهجوم
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, attackRadius);

        foreach (Collider2D player in hitPlayers)
        {
            if (player.CompareTag("Player"))
            {
                if (player.TryGetComponent<PlayerHealth>(out var health))
                {
                    health.TakeDamage(10);
                    Debug.Log("أصاب اللاعب!");
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        // رسم دائرة الهجوم
        Gizmos.color = attackPointColor;
        Gizmos.DrawWireSphere(transform.position, attackRadius);

        // رسم خط من العدو لنقطة الهجوم
        if (enemy != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawLine(enemy.position, transform.position);
        }
    }
}