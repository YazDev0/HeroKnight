using UnityEngine;
using System.Collections;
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

    [Header("Hit Delay")]
    [SerializeField] private float hitDelay = 0.05f; // ⏱️ تأخير الضربة

    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();
    private Coroutine hitRoutine;

    private void Awake()
    {
        attack1Hitbox.enabled = false;
        attack2Hitbox.enabled = false;
    }

    private void OnEnable()
    {
        ComboSystem.OnComboAttack += StartHitboxWithDelay;
        ComboSystem.OnComboEnd += DisableAllHitboxes;
    }

    private void OnDisable()
    {
        ComboSystem.OnComboAttack -= StartHitboxWithDelay;
        ComboSystem.OnComboEnd -= DisableAllHitboxes;
    }

    // 🔹 يبدأ الضربة مع تأخير
    private void StartHitboxWithDelay(int attackIndex)
    {
        if (hitRoutine != null)
            StopCoroutine(hitRoutine);

        hitRoutine = StartCoroutine(EnableHitboxAfterDelay(attackIndex));
    }

    private IEnumerator EnableHitboxAfterDelay(int attackIndex)
    {
        hitEnemies.Clear();
        DisableAllHitboxes();

        yield return new WaitForSeconds(hitDelay);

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

        int damage = attack1Hitbox.enabled ? attack1Damage : attack2Damage;
        other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

        CameraShake.Instance?.Shake(); // 🎥 Camera Shake

        hitEnemies.Add(other.gameObject);
    }
}
