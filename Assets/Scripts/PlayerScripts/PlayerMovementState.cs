using System;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovementState : MonoBehaviour
{
    public enum MoveState { Idle, Run, Jump, Fall, Double_Jump, Attack1, Attack2 }
    public MoveState CurrentMoveState { get; private set; }
    public static event Action<MoveState> OnPlayerMoveStateChanged;

    [SerializeField] private Animator animator;
    [FormerlySerializedAs("rigidbody")]
    [SerializeField] private Rigidbody2D rb;
    private ComboSystem combo;

    private void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
        if (!rb) rb = GetComponent<Rigidbody2D>();
        combo = GetComponent<ComboSystem>();
    }

    private void Update() => ResumeLocomotion();

    public void ResumeLocomotion()
    {
        if (!isActiveAndEnabled || Time.timeScale <= 0 || (combo && combo.IsAttacking)) return;
        Vector2 velocity = rb.linearVelocity;
        if (velocity.y > 0.01f)
            SetMoveState(CurrentMoveState == MoveState.Double_Jump ? MoveState.Double_Jump : MoveState.Jump);
        else if (velocity.y < -0.01f)
            SetMoveState(MoveState.Fall);
        else
            SetMoveState(Mathf.Abs(velocity.x) > 0.01f ? MoveState.Run : MoveState.Idle);
    }

    public void SetMoveState(MoveState state)
    {
        bool attack = state == MoveState.Attack1 || state == MoveState.Attack2;
        if (!attack && (state == CurrentMoveState || (combo && combo.IsAttacking))) return;

        string clip = state == MoveState.Attack1 ? "Attack"
            : state == MoveState.Double_Jump ? "Jump" : state.ToString();
        animator.Play(clip, 0, 0f);
        CurrentMoveState = state;
        OnPlayerMoveStateChanged?.Invoke(state);
    }
}
