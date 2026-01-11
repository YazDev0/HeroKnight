using UnityEngine;
using System.Collections;

public class AttackHitbox : MonoBehaviour
{
    [Header("Attack Point")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 0.5f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private string enemyTag = "Enemy";

    [Header("Damage")]
    [SerializeField] private int attack1Damage = 1;
    [SerializeField] private int attack2Damage = 2;

    [Header("Flip")]
    [SerializeField] private SpriteRenderer playerSprite; // نفس الـ SpriteRenderer المستخدم في FlipCharcterX
    private float xPosLastFrame;

    [Header("Hit Delay")]
    [SerializeField] private float hitDelay = 0.05f;

    private Vector3 defaultLocalPos;

    private void Start()
    {
        defaultLocalPos = attackPoint.localPosition;
        xPosLastFrame = transform.position.x;
    }

    private void OnEnable()
    {
        ComboSystem.OnComboAttack += TriggerHit;
    }

    private void OnDisable()
    {
        ComboSystem.OnComboAttack -= TriggerHit;
    }

    private void Update()
    {
        FlipAttackPointWithMovement();
    }

    private void TriggerHit(int attackIndex)
    {
        StartCoroutine(DoHitWithDelay(attackIndex, hitDelay));
    }

    private IEnumerator DoHitWithDelay(int attackIndex, float delay)
    {
        yield return new WaitForSeconds(delay);

        int damage = attackIndex == 1 ? attack1Damage : attack2Damage;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRadius,
            enemyLayer
        );

        foreach (var hit in hits)
        {
            if (hit.CompareTag(enemyTag))
            {
                Debug.Log("Enemy Hit: " + hit.name + " | Attack Index: " + attackIndex + " | Damage: " + damage);
                hit.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    private void FlipAttackPointWithMovement()
    {
        if (playerSprite == null || attackPoint == null) return;

        float dir;

        if (transform.position.x > xPosLastFrame)
            dir = 1f;  // يتحرك يمين
        else if (transform.position.x < xPosLastFrame)
            dir = -1f; // يتحرك يسار
        else
            return;    // لم يتحرك → لا نغير موقع AttackPoint

        // تحديث موقع AttackPoint بناءً على الحركة
        attackPoint.localPosition = new Vector3(
            Mathf.Abs(defaultLocalPos.x) * dir,
            defaultLocalPos.y,
            defaultLocalPos.z
        );

        xPosLastFrame = transform.position.x;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
