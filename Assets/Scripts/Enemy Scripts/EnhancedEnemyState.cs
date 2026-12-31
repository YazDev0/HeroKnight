using UnityEngine;

public class EnhancedEnemyState : MonoBehaviour
{
    public enum EnemyState { Idle, Patrol, Chase, Attack, AttackDelay, Hit, Death }
    public EnemyState currentState { get; private set; }

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Patrol Settings")]
    [SerializeField] private Transform leftPatrolPoint;
    [SerializeField] private Transform rightPatrolPoint;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float waitTimeAtEdge = 1f;
    private bool movingRight = true;
    private float patrolResumeAt;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float chaseSpeed = 3f;
    [SerializeField] private float verticalTolerance = 0.5f;

    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float betweenAttacksDelay = 1.0f;
    [SerializeField, Min(0)] private float hitRecovery = 0.3f;
    private float attackReadyAt;
    private float stateEndsAt;
    private bool hitChecked;
    private bool facingRight = true;
    private PlayerHealth target;
    private Color normalColor;
    private string playing;

    [Header("Death Settings")]
    [SerializeField] private GameObject deathParticlePrefab;
    [SerializeField] private float particleDestroyTime = 2f;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private bool disableSpriteOnDeath = true;

    [Header("Gizmos Settings")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color patrolColor = Color.green;
    [SerializeField] private Color detectionColor = new Color(1f, 0.5f, 0f, 0.5f);
    [SerializeField] private Color attackColor = Color.red;
    [SerializeField] private Color chaseColor = Color.yellow;

    private void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!animator) animator = GetComponent<Animator>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer) normalColor = spriteRenderer.color;
        if (deathParticlePrefab && deathParticlePrefab.transform.IsChildOf(transform))
            deathParticlePrefab.SetActive(false);
        SetPlayer(player);
    }

    public bool HasPlayer => player && player.gameObject.activeInHierarchy && target && !target.IsDead;

    public void SetPlayer(Transform value)
    {
        player = value;
        target = player ? player.GetComponent<PlayerHealth>() : null;
    }

    public void Configure(Transform hero, EnemyWaveManager.EnemyWave wave)
    {
        if (hero) SetPlayer(hero);
        // Older levels serialize unset multipliers and ranges as zero.
        attackDamage = Mathf.Max(1, Mathf.RoundToInt(attackDamage * Mathf.Max(1f, wave.damageMultiplier)));
        float speed = Mathf.Max(1f, wave.speedMultiplier);
        patrolSpeed *= speed;
        chaseSpeed *= speed;
        if (wave.attackRange > 0) attackRange = wave.attackRange;
        if (wave.detectionRange > 0) detectionRange = wave.detectionRange;
        detectionRange = Mathf.Max(detectionRange, attackRange);
    }

    private void FixedUpdate()
    {
        if (currentState == EnemyState.Death) return;

        // Detection cannot interrupt a swing, a stagger or the recovery period.
        if (currentState == EnemyState.Attack)
        {
            if (Time.time >= stateEndsAt) OnAttackEnd();
            return;
        }
        if (currentState == EnemyState.Hit)
        {
            if (Time.time < stateEndsAt) return;
            if (spriteRenderer) spriteRenderer.color = normalColor;
        }
        if (currentState == EnemyState.AttackDelay && Time.time < stateEndsAt) return;

        if (!InRange(detectionRange))
        {
            Patrol();
            return;
        }

        float dx = player.position.x - transform.position.x;
        Face(dx);
        if (Mathf.Abs(dx) > attackRange)
        {
            Move(EnemyState.Chase, Mathf.Sign(dx) * chaseSpeed);
            return;
        }

        if (Time.time < attackReadyAt)
        {
            Move(EnemyState.Idle, 0);
            return;
        }

        currentState = EnemyState.Attack;
        StopMoving();
        hitChecked = false;
        attackReadyAt = Time.time + attackCooldown;
        stateEndsAt = Time.time + 1.25f; // Safety exit if the animation is interrupted.
        Play("AttackEnemy");
    }

    private bool InRange(float range)
    {
        return HasPlayer && Mathf.Abs(player.position.x - transform.position.x) <= range
            && Mathf.Abs(player.position.y - transform.position.y) <= verticalTolerance;
    }

    private void Patrol()
    {
        if (!leftPatrolPoint || !rightPatrolPoint || Time.time < patrolResumeAt)
        {
            Move(EnemyState.Idle, 0);
            return;
        }

        Transform point = movingRight ? rightPatrolPoint : leftPatrolPoint;
        float dx = point.position.x - transform.position.x;
        if (Mathf.Abs(dx) <= Mathf.Max(0.05f, patrolSpeed * Time.fixedDeltaTime))
        {
            movingRight = !movingRight;
            patrolResumeAt = Time.time + waitTimeAtEdge;
            Move(EnemyState.Idle, 0);
            return;
        }
        Face(dx);
        Move(EnemyState.Patrol, Mathf.Sign(dx) * patrolSpeed);
    }

    private void Face(float dx)
    {
        if (Mathf.Abs(dx) < 0.001f) return;
        facingRight = dx > 0;
        if (spriteRenderer) spriteRenderer.flipX = !facingRight;
    }

    private void StopMoving() => rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

    private void Move(EnemyState state, float speed)
    {
        currentState = state;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        Play(speed == 0 ? "IdleEnemy" : "RunEnemy");
    }

    private void Play(string state)
    {
        if (!animator || playing == state) return;
        playing = state;
        animator.Play(state, 0, 0f);
    }

    // Animation events. A miss consumes the swing too.
    public void OnAttackHit()
    {
        if (currentState != EnemyState.Attack || hitChecked || Time.timeScale <= 0) return;
        hitChecked = true;
        if (!InRange(attackRange)) return;
        float dx = player.position.x - transform.position.x;
        if ((facingRight ? dx : -dx) >= 0) target.TakeDamage(attackDamage);
    }

    public void OnAttackEnd()
    {
        if (currentState != EnemyState.Attack) return;
        currentState = EnemyState.AttackDelay;
        stateEndsAt = Time.time + betweenAttacksDelay;
        attackReadyAt = Mathf.Max(attackReadyAt, stateEndsAt);
        Play("IdleEnemy");
    }

    public void TakeHit()
    {
        if (currentState == EnemyState.Death) return;
        currentState = EnemyState.Hit;
        stateEndsAt = Time.time + hitRecovery;
        StopMoving();
        // All three enemy controllers have IdleEnemy. Only one has a HitEnemy state.
        Play("IdleEnemy");
        if (spriteRenderer) spriteRenderer.color = new Color(1f, 0.45f, 0.45f, normalColor.a);
    }

    public void Die()
    {
        if (currentState == EnemyState.Death) return;
        currentState = EnemyState.Death;
        rb.simulated = false;
        if (animator) animator.enabled = false;
        if (disableSpriteOnDeath && spriteRenderer) spriteRenderer.enabled = false;

        if (deathParticlePrefab)
        {
            var effect = Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
            effect.SetActive(true);
            Destroy(effect, particleDestroyTime);
        }
        if (deathSound) AudioSource.PlayClipAtPoint(deathSound, transform.position);

        Destroy(gameObject, 0.5f);
        if (TryGetComponent<EnemyWaveLink>(out var link)) link.NotifyDeath();
    }

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        DrawPatrolGizmos();
        DrawDetectionGizmos();
        DrawAttackGizmos();
        DrawMovementDirection();
    }

    void DrawPatrolGizmos()
    {
        if (leftPatrolPoint != null && rightPatrolPoint != null)
        {
            Gizmos.color = patrolColor;
            Gizmos.DrawSphere(leftPatrolPoint.position, 0.2f);
            Gizmos.DrawSphere(rightPatrolPoint.position, 0.2f);
            Gizmos.DrawLine(leftPatrolPoint.position, rightPatrolPoint.position);
        }
    }

    void DrawDetectionGizmos()
    {
        Gizmos.color = detectionColor;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }

    void DrawAttackGizmos()
    {
        Gizmos.color = attackColor;
        Gizmos.DrawWireCube(transform.position, new Vector3(attackRange * 2, verticalTolerance * 2, 0.1f));
    }

    void DrawMovementDirection()
    {
        if (currentState == EnemyState.Chase && player)
        {
            Gizmos.color = chaseColor;
            Gizmos.DrawLine(transform.position, player.position);
        }
        if (currentState == EnemyState.Patrol)
        {
            Gizmos.color = movingRight ? Color.green : Color.yellow;
            Vector3 arrowEnd = transform.position + (movingRight ? Vector3.right : Vector3.left) * 1f;
            Gizmos.DrawLine(transform.position, arrowEnd);
        }
    }
}