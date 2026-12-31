using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Rigidbody2D body;
    private float horizontal;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Time.timeScale <= 0) return;
        horizontal = Input.GetAxisRaw("Horizontal");
        if (horizontal != 0) spriteRenderer.flipX = horizontal < 0;
    }

    private void FixedUpdate()
    {
        body.linearVelocity = new Vector2(horizontal * speed, body.linearVelocity.y);
    }
}
