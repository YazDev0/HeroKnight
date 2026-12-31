using UnityEngine;

[RequireComponent(typeof(ComboSystem))]
public class ComboListener : MonoBehaviour
{
    [SerializeField] private PlayerMovementState movementState;
    private ComboSystem combo;

    private void Awake()
    {
        combo = GetComponent<ComboSystem>();
        if (!movementState) movementState = GetComponent<PlayerMovementState>();
    }

    private void OnEnable()
    {
        combo.OnComboAttack += PlayAttack;
        combo.OnComboEnd += movementState.ResumeLocomotion;
    }

    private void OnDisable()
    {
        combo.OnComboAttack -= PlayAttack;
        combo.OnComboEnd -= movementState.ResumeLocomotion;
    }

    private void PlayAttack(int index)
    {
        movementState.SetMoveState(index == 1
            ? PlayerMovementState.MoveState.Attack1
            : PlayerMovementState.MoveState.Attack2);
    }
}
