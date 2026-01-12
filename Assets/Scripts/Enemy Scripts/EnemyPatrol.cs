using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    [Header("Environment")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float checkRadius = 0.1f;

    private Transform targetPoint;

    private void Start()
    {
        targetPoint = pointB;
    }

    private void Update()
    {
        Patrol();
    }

    private void Patrol()
    {
        if (targetPoint == null) return;

        // ÊÍŞŞ ãä ÇáÃÑÖ æÇáÌÏÇÑ
        if (!IsGrounded() || IsWallAhead())
        {
            targetPoint = targetPoint == pointA ? pointB : pointA;
            return;
        }

        // ÇáÊÍÑß äÍæ ÇáåÏİ
        transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, speed * Time.deltaTime);

        // Flip
        transform.localScale = new Vector3(targetPoint.position.x > transform.position.x ? 1 : -1, 1, 1);

        // ÊÛííÑ ÇáåÏİ ÚäÏ ÇáæÕæá
        if (Vector2.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            targetPoint = targetPoint == pointA ? pointB : pointA;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
    }

    private bool IsWallAhead()
    {
        return Physics2D.OverlapCircle(wallCheck.position, checkRadius, wallLayer);
    }
}
