using UnityEngine;
using System.Collections;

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
    private bool isWaiting = false;
    private float waitTimer = 0f;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float chaseSpeed = 3f;
    [SerializeField] private float verticalTolerance = 0.5f;

    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float betweenAttacksDelay = 1.0f;
    private bool isAttacking = false;
    private bool canAttack = true;
    private Coroutine attackDelayCoroutine;
    private float lastAttackTime = 0f;

    [Header("Death Settings")]
    [SerializeField] private GameObject deathParticlePrefab; // ⭐ بارتكل الموت الجديد
    [SerializeField] private float particleDestroyTime = 2f;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private bool disableSpriteOnDeath = true;

    [Header("Gizmos Settings")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color patrolColor = Color.green;
    [SerializeField] private Color detectionColor = new Color(1f, 0.5f, 0f, 0.5f);
    [SerializeField] private Color attackColor = Color.red;
    [SerializeField] private Color chaseColor = Color.yellow;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        currentState = EnemyState.Patrol;

        Debug.Log("✅ نظام العدو مع بارتكل الموت يعمل");
    }

    void Update()
    {
        if (currentState == EnemyState.Death) return;

        CheckPlayerDetection();
        UpdateEnemyBehavior();
        UpdateAnimation();

        // Debug
        if (Input.GetKeyDown(KeyCode.F1))
        {
            DebugCooldownStatus();
        }
    }

    void CheckPlayerDetection()
    {
        if (player == null)
        {
            if (currentState != EnemyState.Patrol)
                SetState(EnemyState.Patrol);
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float verticalDistance = Mathf.Abs(transform.position.y - player.position.y);

        bool isPlayerOnSameLevel = verticalDistance <= verticalTolerance;

        bool isCooldownOver = Time.time >= lastAttackTime + attackCooldown;

        if (distanceToPlayer <= attackRange && isPlayerOnSameLevel && canAttack && !isAttacking && isCooldownOver)
        {
            SetState(EnemyState.Attack);
        }
        else if (distanceToPlayer <= detectionRange && isPlayerOnSameLevel && !isAttacking)
        {
            SetState(EnemyState.Chase);
        }
        else if ((currentState == EnemyState.Chase || currentState == EnemyState.Attack || currentState == EnemyState.AttackDelay)
                && distanceToPlayer > detectionRange)
        {
            SetState(EnemyState.Patrol);
        }
    }

    void UpdateEnemyBehavior()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:
                EdgePatrol();
                break;

            case EnemyState.Chase:
                ChasePlayer();
                break;

            case EnemyState.Attack:
                StartAttack();
                break;

            case EnemyState.AttackDelay:
                rb.linearVelocity = Vector2.zero;
                break;

            case EnemyState.Idle:
                rb.linearVelocity = Vector2.zero;
                break;
        }

        UpdateFacingDirection();
    }

    void EdgePatrol()
    {
        if (leftPatrolPoint == null || rightPatrolPoint == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isWaiting)
        {
            waitTimer += Time.deltaTime;
            rb.linearVelocity = Vector2.zero;

            if (waitTimer >= waitTimeAtEdge)
            {
                isWaiting = false;
                waitTimer = 0f;
                movingRight = !movingRight;
            }
            return;
        }

        Transform targetPoint = movingRight ? rightPatrolPoint : leftPatrolPoint;
        Vector2 direction = (targetPoint.position - transform.position).normalized;
        rb.linearVelocity = direction * patrolSpeed;

        float distanceToTarget = Vector2.Distance(transform.position, targetPoint.position);

        if (distanceToTarget < 0.2f)
        {
            isWaiting = true;
            waitTimer = 0f;
        }
    }

    void ChasePlayer()
    {
        if (player == null)
        {
            SetState(EnemyState.Patrol);
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * chaseSpeed;
    }

    void StartAttack()
    {
        rb.linearVelocity = Vector2.zero;

        if (!isAttacking && canAttack && Time.time >= lastAttackTime + attackCooldown)
        {
            Debug.Log("⚔️ بدء الهجوم!");
            isAttacking = true;
            canAttack = false;
            lastAttackTime = Time.time;

            if (animator != null)
                animator.Play("AttackEnemy", 0, 0f);
        }
    }

    // ============ الموت ببارتكل ============

    public void Die()
    {
        if (currentState == EnemyState.Death) return;

        SetState(EnemyState.Death);
        rb.linearVelocity = Vector2.zero;

        // ⭐⭐⭐ تعطيل الأنيميشن والمكونات ⭐⭐⭐
        if (animator != null)
            animator.enabled = false;

        if (disableSpriteOnDeath && spriteRenderer != null)
            spriteRenderer.enabled = false;

        // تعطيل الكولايذر إذا وجد
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        // ⭐⭐⭐ توليد بارتكل الموت ⭐⭐⭐
        SpawnDeathParticles();

        // ⭐⭐⭐ تشغيل صوت الموت ⭐⭐⭐
        PlayDeathSound();

        // ⭐⭐⭐ إلغاء أي كوروتين جاري ⭐⭐⭐
        if (attackDelayCoroutine != null)
        {
            StopCoroutine(attackDelayCoroutine);
            attackDelayCoroutine = null;
        }

        // ⭐⭐⭐ تدمير العدو بعد مدة ⭐⭐⭐
        Invoke("DestroyEnemy", 0.5f);
    }

    void SpawnDeathParticles()
    {
        if (deathParticlePrefab != null)
        {
            // توليد البارتكل في مكان العدو
            GameObject particle = Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);

            // تدمير البارتكل بعد فترة
            Destroy(particle, particleDestroyTime);

            Debug.Log($"💥 تم توليد بارتكل الموت: {deathParticlePrefab.name}");
        }
        else
        {
            Debug.LogWarning("⚠️ deathParticlePrefab غير معين! لا يوجد بارتكل للموت");

            // بديل: إنشاء بارتكل بسيط برمجياً
            CreateSimpleParticle();
        }
    }

    void CreateSimpleParticle()
    {
        // إنشاء بارتكل بسيط برمجياً إذا مافيه بريفاب
        GameObject simpleParticle = new GameObject("SimpleDeathParticle");
        simpleParticle.transform.position = transform.position;

        ParticleSystem ps = simpleParticle.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = Color.red;
        main.startSize = 0.5f;
        main.startSpeed = 5f;
        main.startLifetime = 1f;

        var emission = ps.emission;
        emission.rateOverTime = 50f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;

        Destroy(simpleParticle, 1f);
    }

    void PlayDeathSound()
    {
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }
    }

    void DestroyEnemy()
    {
        Debug.Log($"☠️ تم تدمير العدو: {gameObject.name}");
        Destroy(gameObject);
    }

    // ============ باقي الدوال (بدون تعديل) ============

    public void OnAttackHit()
    {
        Debug.Log("💥 حدث الضربة!");
        ApplyDamageToPlayer();
    }

    public void OnAttackEnd()
    {
        if (isAttacking)
        {
            isAttacking = false;
            SetState(EnemyState.AttackDelay);
        }
    }

    IEnumerator WaitAndDecideNextAction()
    {
        yield return new WaitForSeconds(betweenAttacksDelay);

        if (player != null && currentState == EnemyState.AttackDelay)
        {
            float distance = Vector2.Distance(transform.position, player.position);
            float verticalDistance = Mathf.Abs(transform.position.y - player.position.y);
            bool isCooldownOver = Time.time >= lastAttackTime + attackCooldown;

            if (distance <= attackRange && verticalDistance <= verticalTolerance && isCooldownOver)
            {
                canAttack = true;
                SetState(EnemyState.Attack);
            }
            else if (distance <= attackRange && verticalDistance <= verticalTolerance && !isCooldownOver)
            {
                canAttack = true;
                SetState(EnemyState.AttackDelay);
            }
            else if (distance <= detectionRange && verticalDistance <= verticalTolerance)
            {
                canAttack = true;
                SetState(EnemyState.Chase);
            }
            else
            {
                canAttack = true;
                SetState(EnemyState.Patrol);
            }
        }
        else
        {
            canAttack = true;
            SetState(EnemyState.Patrol);
        }
    }

    void ApplyDamageToPlayer()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        float verticalDistance = Mathf.Abs(transform.position.y - player.position.y);

        if (distance <= attackRange && verticalDistance <= verticalTolerance)
        {
            if (player.TryGetComponent<PlayerHealth>(out var health))
            {
                health.TakeDamage(attackDamage);
                Debug.Log($"🔪 ضرر: {attackDamage}");
            }
        }
    }

    void UpdateFacingDirection()
    {
        if (player != null && (currentState == EnemyState.Chase || currentState == EnemyState.Attack || currentState == EnemyState.AttackDelay))
        {
            bool shouldFaceRight = player.position.x > transform.position.x;
            UpdateSpriteDirection(shouldFaceRight);
        }
        else if (currentState == EnemyState.Patrol)
        {
            UpdateSpriteDirection(movingRight);
        }
    }

    void UpdateSpriteDirection(bool faceRight)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !faceRight;
        }
        else
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (faceRight ? 1 : -1);
            transform.localScale = scale;
        }
    }

    void UpdateAnimation()
    {
        if (currentState == EnemyState.Attack ||
            currentState == EnemyState.AttackDelay ||
            currentState == EnemyState.Hit ||
            currentState == EnemyState.Death)
            return;

        if ((currentState == EnemyState.Chase || currentState == EnemyState.Patrol) && rb.linearVelocity.magnitude > 0.1f)
        {
            if (animator != null)
                animator.Play("RunEnemy");
        }
        else
        {
            if (animator != null)
                animator.Play("IdleEnemy");
        }
    }

    public void SetState(EnemyState newState)
    {
        if (currentState == newState) return;

        Debug.Log($"🔄 {currentState} -> {newState}");
        currentState = newState;

        if (newState != EnemyState.Attack && newState != EnemyState.AttackDelay)
        {
            canAttack = true;
            isAttacking = false;

            if (attackDelayCoroutine != null)
            {
                StopCoroutine(attackDelayCoroutine);
                attackDelayCoroutine = null;
            }
        }
    }

    public void TakeHit()
    {
        if (currentState == EnemyState.Death) return;

        SetState(EnemyState.Hit);
        if (animator != null)
            animator.Play("HitEnemy");

        isAttacking = false;
        canAttack = true;

        if (attackDelayCoroutine != null)
        {
            StopCoroutine(attackDelayCoroutine);
            attackDelayCoroutine = null;
        }

        Invoke(nameof(ReturnFromHit), 0.5f);
    }

    void ReturnFromHit()
    {
        if (player != null)
        {
            float distance = Vector2.Distance(transform.position, player.position);
            float verticalDistance = Mathf.Abs(transform.position.y - player.position.y);

            if (distance <= attackRange && verticalDistance <= verticalTolerance)
            {
                SetState(EnemyState.Attack);
            }
            else if (distance <= detectionRange && verticalDistance <= verticalTolerance)
            {
                SetState(EnemyState.Chase);
            }
            else
            {
                SetState(EnemyState.Patrol);
            }
        }
        else
        {
            SetState(EnemyState.Patrol);
        }
    }

    void DebugCooldownStatus()
    {
        float timeSinceLastAttack = Time.time - lastAttackTime;
        float cooldownRemaining = Mathf.Max(0, attackCooldown - timeSinceLastAttack);

        Debug.Log("=== حالة الكولداون ===");
        Debug.Log($"آخر هجوم: منذ {timeSinceLastAttack:F1} ثانية");
        Debug.Log($"الكولداون المتبقي: {cooldownRemaining:F1} ثانية");
        Debug.Log($"يمكن الهجوم: {timeSinceLastAttack >= attackCooldown}");
    }

    // ============ GIZMOS ============
    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        DrawPatrolGizmos();
        DrawDetectionGizmos();
        DrawAttackGizmos();
        DrawVerticalToleranceGizmos();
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
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    void DrawVerticalToleranceGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.2f);
        Vector3 boxSize = new Vector3(attackRange * 2, verticalTolerance * 2, 0.1f);
        Gizmos.DrawWireCube(transform.position, boxSize);
    }

    void DrawMovementDirection()
    {
        if (currentState == EnemyState.Patrol)
        {
            Gizmos.color = movingRight ? Color.green : Color.yellow;
            Vector3 arrowEnd = transform.position + (movingRight ? Vector3.right : Vector3.left) * 1f;
            Gizmos.DrawLine(transform.position, arrowEnd);
        }
    }
}