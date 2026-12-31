using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ComboSystem))]
public class AttackHitBox : MonoBehaviour
{
    [SerializeField] private PolygonCollider2D attack1Hitbox;
    [SerializeField] private PolygonCollider2D attack2Hitbox;
    [SerializeField, Min(1)] private int attack1Damage = 1;
    [SerializeField, Min(1)] private int attack2Damage = 2;

    private readonly HashSet<EnemyHealthSystem> hits = new HashSet<EnemyHealthSystem>();
    private readonly List<Collider2D> contacts = new List<Collider2D>();
    private ComboSystem combo;
    private PolygonCollider2D active;
    private int damage;

    private void Awake() => combo = GetComponent<ComboSystem>();

    private void OnEnable()
    {
        DisableAllHitboxes();
        combo.OnAttackEvent += OpenWindow;
        combo.OnSwingEnd += DisableAllHitboxes;
    }

    private void OnDisable()
    {
        combo.OnAttackEvent -= OpenWindow;
        combo.OnSwingEnd -= DisableAllHitboxes;
        DisableAllHitboxes();
    }

    private void OpenWindow(int index)
    {
        DisableAllHitboxes();
        active = index == 1 ? attack1Hitbox : attack2Hitbox;
        damage = index == 1 ? attack1Damage : attack2Damage;
        if (!active) return;

        if (active.TryGetComponent<AttackFlipSimple>(out var flip)) flip.ApplyFacing();
        active.enabled = true;
        // A short swing can open and close between two physics ticks.
        Physics2D.SyncTransforms();
        CheckHits();
    }

    public void DisableAllHitboxes()
    {
        active = null;
        if (attack1Hitbox) attack1Hitbox.enabled = false;
        if (attack2Hitbox) attack2Hitbox.enabled = false;
        hits.Clear();
    }

    private void FixedUpdate()
    {
        if (active) CheckHits();
    }

    private void CheckHits()
    {
        // Query only the sword. Trigger callbacks on the root also see body contacts.
        active.Overlap(new ContactFilter2D { useTriggers = true }, contacts);
        bool landed = false;
        foreach (Collider2D contact in contacts)
        {
            var health = contact.GetComponentInParent<EnemyHealthSystem>();
            if (!health || health.IsDead || !hits.Add(health)) continue;
            health.TakeDamage(damage);
            landed = true;
        }
        if (landed && CameraShake.Instance) CameraShake.Instance.Shake();
    }
}
