using UnityEngine;

public class PlayerJump : MonoBehaviour
{

    [SerializeField] private PlayerMovementState playerMovementState;
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private float jumpForce = 6;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float doubleJumpForce;
    private float playerHalfHeight;
    private bool canDoubleJump;





    private void Start()
    {
        playerHalfHeight = spriteRenderer.bounds.extents.y;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && GetIsGrounded())
        {
            playerMovementState.SetMoveState(PlayerMovementState.MoveState.Jump);

            Jump(jumpForce);
        }
        else if (Input.GetKeyDown(KeyCode.Space) && !GetIsGrounded() && canDoubleJump)
        {
            rigidbody.linearVelocity = Vector2.zero;
            rigidbody.angularVelocity = 0;
            Jump(doubleJumpForce);
            canDoubleJump = false;
            playerMovementState.SetMoveState(PlayerMovementState.MoveState.Double_Jump);

        }
    }

    private bool GetIsGrounded()
    {
        bool hit =  Physics2D.Raycast(transform.position, Vector2.down, playerHalfHeight + 0.1f, LayerMask.GetMask("Ground"));
        if(hit)
        {
            canDoubleJump = true;
        }

        return hit;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GetIsGrounded();
    }

    private void Jump(float force)
    {
        rigidbody.AddForce(Vector2.up * force, ForceMode2D.Impulse);
   
    
    }
}
