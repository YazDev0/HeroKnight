using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
public class PlayerMovementState : MonoBehaviour
{

    public enum MoveState
    {
        Idle,
        Run,
        Jump,
        Fall,
        Double_Jump,
        Attack1,
        Attack2,
    }
    public MoveState CurrentMoveState { get; private set; }


    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidbody;
    private const string idleAnim = "Idle";
    private const string runAnim = "Run";
    private const string jumpAnim = "Jump";
    private const string fallAnim = "Fall";
    private const string doubleJumpAnim = "Jump";
    private const string Attack1Anim = "Attack";
    private const string Attack2Anim = "Attack2";

    public static Action<MoveState> OnPlayerMoveStateChanged;
    private float xPostLastFrame;




    private void Update()
    {
        if (transform.position.x == xPostLastFrame && rigidbody.linearVelocity.y == 0)
        {
            SetMoveState(MoveState.Idle);
        }
        else if (transform.position.x != xPostLastFrame && rigidbody.linearVelocity.y == 0)
        {
            SetMoveState(MoveState.Run);
        }
        else if (rigidbody.linearVelocity.y < 0)
        {
            SetMoveState(MoveState.Fall);
        }
            xPostLastFrame = transform.position.x;
    }

    public void SetMoveState(MoveState moveState)
    {
        if (moveState == CurrentMoveState) return; 
        switch(moveState)
        {
            case MoveState.Idle:
                HandleIdle();
                break;

            case MoveState.Run:
                HandleRun();
                break;

            case MoveState.Jump:
                HandleJump();
                break;

            case MoveState.Fall:
                HandleFall();
                break;

            case MoveState.Double_Jump:
                HandleDoubleJump();
                break;

            case MoveState.Attack1:
                HandleAttack1();
                break;

            case MoveState.Attack2:
                HandleAttack2();
                break;

            default:
                Debug.LogError($"Invalid movement state: {moveState}");
                break;
        }
        OnPlayerMoveStateChanged?.Invoke( moveState );
        CurrentMoveState = moveState;
    }

     private void HandleIdle()
    {
        animator.Play(idleAnim);
    }

    private void HandleRun()
    {
        animator.Play(runAnim);

    }
    private void HandleJump()
    {
        animator.Play(jumpAnim);

    }
    private void HandleFall()
    {
        animator.Play(fallAnim);

    }
    private void HandleDoubleJump()
    {
        animator.Play(jumpAnim);

    }

    private void HandleAttack1()
    {
        animator.Play(Attack1Anim);

    }

    private void HandleAttack2()
    {
        animator.Play(Attack2Anim);

    }

}


