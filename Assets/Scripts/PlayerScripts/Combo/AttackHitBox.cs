using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    [Header("Hitboxes")]
    [SerializeField] private PolygonCollider2D attack1Hitbox;
    [SerializeField] private PolygonCollider2D attack2Hitbox;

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

    // 🔥 استدعاء من Animation Event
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

        int damage = 1;

        Debug.Log("Enemy Hit: " + other.name + " | Damage: " + damage);

        other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        hitEnemies.Add(other.gameObject);
    }
}
