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
    [SerializeField] private float attackCooldown = 1.5f; // ⭐ هذا الكولداون
    [SerializeField] private float betweenAttacksDelay = 1.0f;
    private bool isAttacking = false;
    private bool canAttack = true;
    private Coroutine attackDelayCoroutine;
    private float lastAttackTime = 0f;

    [Header("Animation Settings")]
    [SerializeField] private float attackAnimationLength = 0.8f; // طول أنيميشن الهجوم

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

        Debug.Log("✅ نظام العدو مع كولداون الأنيميشن يعمل");

        // ⭐ حساب طول أنيميشن الهجوم تلقائياً
        CalculateAttackAnimationLength();
    }

    void Update()
    {
        if (currentState == EnemyState.Death) return;

        CheckPlayerDetection();
        UpdateEnemyBehavior();
        UpdateCooldown();
        UpdateAnimation();

        // Debug
        if (Input.GetKeyDown(KeyCode.F1))
        {
            DebugCooldownStatus();
        }
    }

    void CalculateAttackAnimationLength()
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "AttackEnemy")
                {
                    attackAnimationLength = clip.length;
                    Debug.Log($"📏 طول أنيميشن الهجوم: {attackAnimationLength:F2} ثانية");
                    break;
                }
            }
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

        // ⭐ التحقق من الكولداون قبل السماح بالهجوم
        bool isCooldownOver = Time.time >= lastAttackTime + attackCooldown;

        // الهجوم أولاً (مع التحقق من الكولداون)
        if (distanceToPlayer <= attackRange && isPlayerOnSameLevel && canAttack && !isAttacking && isCooldownOver)
        {
            SetState(EnemyState.Attack);
        }
        // ثم المطاردة
        else if (distanceToPlayer <= detectionRange && isPlayerOnSameLevel && !isAttacking)
        {
            SetState(EnemyState.Chase);
        }
        // إذا ابتعد اللاعب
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
                // لا شيء - مجرد انتظار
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

        // إذا كان ينتظر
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

        // تحديد نقطة الهدف
        Transform targetPoint = movingRight ? rightPatrolPoint : leftPatrolPoint;

        // التحرك نحو الهدف
        Vector2 direction = (targetPoint.position - transform.position).normalized;
        rb.linearVelocity = direction * patrolSpeed;

        // التحقق من الوصول للنقطة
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
        // توقف عن الحركة
        rb.linearVelocity = Vector2.zero;

        // ابدأ الهجوم إذا كان جاهز والكولداون انتهى
        if (!isAttacking && canAttack && Time.time >= lastAttackTime + attackCooldown)
        {
            Debug.Log("⚔️ بدء الهجوم!");
            isAttacking = true;
            canAttack = false;
            lastAttackTime = Time.time; // ⭐ تحديث وقت آخر هجوم

            animator.Play("AttackEnemy", 0, 0f);

            // ⭐ بدء كوروتين للتحقق من انتهاء الأنيميشن
            StartCoroutine(MonitorAttackAnimation());
        }
    }

    IEnumerator MonitorAttackAnimation()
    {
        // انتظار حتى ينتهي أنيميشن الهجوم
        yield return new WaitForSeconds(attackAnimationLength);

        // إذا كان لا يزال في حالة الهجوم، ننهيه
        if (currentState == EnemyState.Attack && isAttacking)
        {
            OnAttackAnimationComplete();
        }
    }

    void OnAttackAnimationComplete()
    {
        Debug.Log("🎬 انتهى أنيميشن الهجوم");
        isAttacking = false;

        // الانتقال إلى حالة التأخير بين الضربات
        SetState(EnemyState.AttackDelay);

        // تشغيل أنيميشن Idle أثناء التأخير
        animator.Play("IdleEnemy");

        // بدء تأخير بين الضربات
        if (attackDelayCoroutine != null)
            StopCoroutine(attackDelayCoroutine);

        attackDelayCoroutine = StartCoroutine(WaitAndDecideNextAction());
    }

    void UpdateCooldown()
    {
        // ⭐ عرض حالة الكولداون في Gizmos
        // الكولداون يتحكم به lastAttackTime
    }

    // ============ أحداث الأنيميشن ============

    public void OnAttackHit()
    {
        Debug.Log("💥 حدث الضربة!");
        ApplyDamageToPlayer();
    }

    public void OnAttackEnd()
    {
        // ⭐ هذا الحدث يُستدعى من نهاية الأنيميشن
        Debug.Log("🏁 حدث نهاية الأنيميشن");

        // هذا احتياطي في حال MonitorAttackAnimation ما اشتغل
        if (isAttacking)
        {
            OnAttackAnimationComplete();
        }
    }

    IEnumerator WaitAndDecideNextAction()
    {
        Debug.Log($"⏳ انتظار {betweenAttacksDelay} ثانية...");

        // انتظار التأخير بين الضربات
        yield return new WaitForSeconds(betweenAttacksDelay);

        // بعد انتهاء التأخير، تقرير الخطوة التالية
        if (player != null && currentState == EnemyState.AttackDelay)
        {
            float distance = Vector2.Distance(transform.position, player.position);
            float verticalDistance = Mathf.Abs(transform.position.y - player.position.y);

            Debug.Log($"📏 بعد التأخير - المسافة: {distance:F1}, الارتفاع: {verticalDistance:F1}");

            // ⭐ التحقق من الكولداون قبل السماح بالهجوم التالي
            bool isCooldownOver = Time.time >= lastAttackTime + attackCooldown;

            // إذا اللاعب لا يزال في مدى الهجوم والكولداون انتهى
            if (distance <= attackRange && verticalDistance <= verticalTolerance && isCooldownOver)
            {
                Debug.Log("🔁 اللاعب لا يزال قريباً والكولداون انتهى، تكرار الهجوم");
                canAttack = true;
                SetState(EnemyState.Attack);
            }
            // إذا الكولداون ما انتهى لكن اللاعب قريب
            else if (distance <= attackRange && verticalDistance <= verticalTolerance && !isCooldownOver)
            {
                float remainingCooldown = (lastAttackTime + attackCooldown) - Time.time;
                Debug.Log($"⏰ اللاعب قريب لكن الكولداون باقي: {remainingCooldown:F1} ثانية");
                canAttack = true;
                SetState(EnemyState.AttackDelay); // يبقى في حالة انتظار
            }
            // إذا اللاعب في مدى المطاردة فقط
            else if (distance <= detectionRange && verticalDistance <= verticalTolerance)
            {
                Debug.Log("🎯 اللاعب ابتعد قليلاً، العودة للمطاردة");
                canAttack = true;
                SetState(EnemyState.Chase);
            }
            // إذا اللاعب ابتعد تماماً
            else
            {
                Debug.Log("🚶 اللاعب ابتعد، العودة للباترول");
                canAttack = true;
                SetState(EnemyState.Patrol);
            }
        }
        else
        {
            Debug.Log("👤 لا يوجد لاعب، العودة للباترول");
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
            // اتجاه نحو اللاعب
            bool shouldFaceRight = player.position.x > transform.position.x;
            UpdateSpriteDirection(shouldFaceRight);
        }
        else if (currentState == EnemyState.Patrol)
        {
            // اتجاه وفقاً للباترول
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
        // لا تغيير إذا كان يهاجم أو في تأخير أو مصاب أو ميت
        if (currentState == EnemyState.Attack ||
            currentState == EnemyState.AttackDelay ||
            currentState == EnemyState.Hit ||
            currentState == EnemyState.Death)
            return;

        if ((currentState == EnemyState.Chase || currentState == EnemyState.Patrol) && rb.linearVelocity.magnitude > 0.1f)
        {
            animator.Play("RunEnemy");
        }
        else
        {
            animator.Play("IdleEnemy");
        }
    }

    public void SetState(EnemyState newState)
    {
        if (currentState == newState) return;

        Debug.Log($"🔄 {currentState} -> {newState}");
        currentState = newState;

        // إعادة تعيين عند تغيير الحالة
        if (newState != EnemyState.Attack && newState != EnemyState.AttackDelay)
        {
            canAttack = true;
            isAttacking = false;

            // إلغاء أي تأخير جاري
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
        animator.Play("HitEnemy");

        isAttacking = false;
        canAttack = true;

        // إلغاء أي تأخير جاري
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

    public void Die()
    {
        SetState(EnemyState.Death);
        animator.Play("DeathEnemy");
        rb.linearVelocity = Vector2.zero;

        // إلغاء أي تأخير جاري
        if (attackDelayCoroutine != null)
        {
            StopCoroutine(attackDelayCoroutine);
            attackDelayCoroutine = null;
        }

        Destroy(gameObject, 2f);
    }

    void DebugCooldownStatus()
    {
        float timeSinceLastAttack = Time.time - lastAttackTime;
        float cooldownRemaining = Mathf.Max(0, attackCooldown - timeSinceLastAttack);

        Debug.Log("=== حالة الكولداون ===");
        Debug.Log($"آخر هجوم: منذ {timeSinceLastAttack:F1} ثانية");
        Debug.Log($"الكولداون المتبقي: {cooldownRemaining:F1} ثانية");
        Debug.Log($"يمكن الهجوم: {timeSinceLastAttack >= attackCooldown}");
        Debug.Log($"طول الأنيميشن: {attackAnimationLength:F2} ثانية");
    }

    // ============ GIZMOS للرسم والتحكم ============

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        // رسم مسار الباترول
        DrawPatrolGizmos();

        // رسم مدى الكشف
        DrawDetectionGizmos();

        // رسم مدى الهجوم
        DrawAttackGizmos();

        // رسم منطقة التسامح الرأسي
        DrawVerticalToleranceGizmos();

        // رسم اتجاه الحركة
        DrawMovementDirection();

        // رسم حالة العدو والكولداون
        DrawStateInfo();
    }

    void DrawPatrolGizmos()
    {
        if (leftPatrolPoint != null && rightPatrolPoint != null)
        {
            Gizmos.color = patrolColor;

            Gizmos.DrawSphere(leftPatrolPoint.position, 0.2f);
            Gizmos.DrawSphere(rightPatrolPoint.position, 0.2f);
            Gizmos.DrawLine(leftPatrolPoint.position, rightPatrolPoint.position);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(leftPatrolPoint.position + Vector3.up * 0.3f, "Left Point", GUI.skin.textField);
            UnityEditor.Handles.Label(rightPatrolPoint.position + Vector3.up * 0.3f, "Right Point", GUI.skin.textField);
#endif
        }
    }

    void DrawDetectionGizmos()
    {
        Gizmos.color = detectionColor;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        if (player != null && Vector2.Distance(transform.position, player.position) <= detectionRange)
        {
            Gizmos.color = chaseColor;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }

    void DrawAttackGizmos()
    {
        Gizmos.color = attackColor;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (player != null && Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawSphere(transform.position, attackRange);
        }
    }

    void DrawVerticalToleranceGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.2f);
        Vector3 boxSize = new Vector3(attackRange * 2, verticalTolerance * 2, 0.1f);
        Gizmos.DrawWireCube(transform.position, boxSize);

        Gizmos.color = Color.cyan;
        Vector3 leftPoint = transform.position + Vector3.left * attackRange;
        Vector3 rightPoint = transform.position + Vector3.right * attackRange;
        Gizmos.DrawLine(leftPoint, rightPoint);
    }

    void DrawMovementDirection()
    {
        if (currentState == EnemyState.Patrol)
        {
            Gizmos.color = movingRight ? Color.green : Color.yellow;
            Vector3 arrowEnd = transform.position + (movingRight ? Vector3.right : Vector3.left) * 1f;
            Gizmos.DrawLine(transform.position, arrowEnd);

            Vector3 arrowHead = arrowEnd + (movingRight ? Vector3.left : Vector3.right) * 0.2f;
            Gizmos.DrawLine(arrowEnd, arrowHead + Vector3.up * 0.1f);
            Gizmos.DrawLine(arrowEnd, arrowHead + Vector3.down * 0.1f);
        }
    }

    void DrawStateInfo()
    {
#if UNITY_EDITOR
        // حساب الوقت المتبقي للكولداون
        float timeSinceLastAttack = Time.time - lastAttackTime;
        float cooldownRemaining = Mathf.Max(0, attackCooldown - timeSinceLastAttack);
        float cooldownPercent = Mathf.Clamp01(timeSinceLastAttack / attackCooldown);

        // عرض حالة العدو
        string stateText = $"State: {currentState}";

        if (currentState == EnemyState.AttackDelay)
        {
            stateText += $"\nالتأخير: {betweenAttacksDelay:F1}s";
        }

        if (cooldownRemaining > 0)
        {
            stateText += $"\nالكولداون: {cooldownRemaining:F1}s";

            // ⭐ رسم شريط الكولداون
            DrawCooldownBar(cooldownPercent);
        }
        else
        {
            stateText += "\nReady For Attack ✓";
        }

        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;
        style.fontStyle = FontStyle.Bold;

        Vector3 labelPosition = transform.position + Vector3.up * 2f;
        UnityEditor.Handles.Label(labelPosition, stateText, style);

        // دائرة صغيرة تشير للاتجاه
        Gizmos.color = spriteRenderer != null && spriteRenderer.flipX ? Color.blue : Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.5f, 0.1f);
#endif
    }

    void DrawCooldownBar(float percent)
    {
#if UNITY_EDITOR
        // رسم شريط تقدم الكولداون
        Vector3 barStart = transform.position + Vector3.up * 1.8f + Vector3.left * 0.5f;
        Vector3 barEnd = transform.position + Vector3.up * 1.8f + Vector3.right * 0.5f;

        // خلفية الشريط (رمادية)
        Gizmos.color = new Color(0.3f, 0.3f, 0.3f, 0.7f);
        Gizmos.DrawLine(barStart, barEnd);

        // الجزء المكتمل (خضراء)
        Vector3 progressEnd = Vector3.Lerp(barStart, barEnd, percent);
        Gizmos.color = Color.Lerp(Color.red, Color.green, percent);
        Gizmos.DrawLine(barStart, progressEnd);

        // حدود الشريط
        Gizmos.color = Color.white;
        Gizmos.DrawLine(barStart, barEnd);
#endif
    }
}