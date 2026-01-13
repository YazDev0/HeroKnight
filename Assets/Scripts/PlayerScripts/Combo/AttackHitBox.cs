using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    [Header("Hitboxes (Polygon Colliders)")]
    [SerializeField] private PolygonCollider2D attack1Hitbox;
    [SerializeField] private PolygonCollider2D attack2Hitbox;

    [Header("Damage")]
    [SerializeField] private int attack1Damage = 1;
    [SerializeField] private int attack2Damage = 2;

    [Header("Enemy Tag")]
    [SerializeField] private string enemyTag = "Enemy";

    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();

    private void Awake()
    {
        attack1Hitbox.enabled = false;
        attack2Hitbox.enabled = false;
    }

    private void OnEnable()
    {
        ComboSystem.OnComboAttack += EnableHitbox;
        ComboSystem.OnComboEnd += DisableAllHitboxes;
    }

    private void OnDisable()
    {
        ComboSystem.OnComboAttack -= EnableHitbox;
        ComboSystem.OnComboEnd -= DisableAllHitboxes;
    }

    private void EnableHitbox(int attackIndex)
    {
        hitEnemies.Clear();
        DisableAllHitboxes();

        if (attackIndex == 1)
            attack1Hitbox.enabled = true;
        else if (attackIndex == 2)
            attack2Hitbox.enabled = true;
    }

    public void DisableAllHitboxes()
    {
        attack1Hitbox.enabled = false;
        attack2Hitbox.enabled = false;
        hitEnemies.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(enemyTag)) return;
        if (hitEnemies.Contains(other.gameObject)) return;

        // تحديد الضرر حسب أي بوليجون مفعل
        int damage = attack1Hitbox.enabled ? attack1Damage : attack2Damage;

        // إرسال الضرر للعدو
        other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

        hitEnemies.Add(other.gameObject);

        Debug.Log("Enemy Hit: " + other.name + " | Damage: " + damage);
    }
}
