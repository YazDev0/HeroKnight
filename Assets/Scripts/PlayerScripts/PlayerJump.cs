using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private PlayerMovementState playerMovementState;
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private float jumpForce = 6;
    [SerializeField] private float doubleJumpForce;
    private CapsuleCollider2D body;
    private bool canDoubleJump;
    private int groundMask;

    private void Awake()
    {
        body = GetComponent<CapsuleCollider2D>();
        groundMask = LayerMask.GetMask("Ground");
    }

    private void Update()
    {
        if (Time.timeScale <= 0 || !Input.GetKeyDown(KeyCode.Space)) return;
        // The swing sprites change size. Only the player's capsule defines the feet.
        Bounds bounds = body.bounds;
        bool grounded = rigidbody.linearVelocity.y <= 0.01f &&
            Physics2D.Raycast(bounds.center, Vector2.down, bounds.extents.y + 0.08f, groundMask);
        if (!grounded && !canDoubleJump) return;

        canDoubleJump = grounded;
        rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 0);
        rigidbody.AddForce(Vector2.up * (grounded ? jumpForce : doubleJumpForce), ForceMode2D.Impulse);
        playerMovementState.SetMoveState(grounded ? PlayerMovementState.MoveState.Jump
            : PlayerMovementState.MoveState.Double_Jump);
    }
}
