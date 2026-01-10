using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField ]private float speed = 5f;
    private Vector2 movement;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator _animator;
    private float xPosLastFrame;


    private void Start()
    {
     spriteRenderer = GetComponent<SpriteRenderer>();
    }



    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        FlipCharcterX();
    }

    private void HandleMovement()
    {
        float input = Input.GetAxisRaw("Horizontal");
        movement.x = input * speed * Time.deltaTime;
        transform.Translate(movement);
        if(input != 0)
        {
            _animator.SetBool("isRunning", true);
        }
        else
                {
            _animator.SetBool("isRunning", false);
        }


    }

    private void FlipCharcterX()
    {
        if (transform.position.x > xPosLastFrame)
        {
            spriteRenderer.flipX = false;
        }
        else if (transform.position.x < xPosLastFrame)
        {
            spriteRenderer.flipX = true;
        }
        xPosLastFrame = transform.position.x;
    }
}
