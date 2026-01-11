using UnityEngine;

public class ComboListener : MonoBehaviour
{
    [SerializeField] private PlayerMovementState movementState;

    private void OnEnable()
    {
        ComboSystem.OnComboAttack += PlayAttack;
        ComboSystem.OnComboEnd += EndCombo;
    }

    private void OnDisable()
    {
        ComboSystem.OnComboAttack -= PlayAttack;
        ComboSystem.OnComboEnd -= EndCombo;
    }

    private void PlayAttack(int index)
    {
        movementState.enabled = false;

        if (index == 1)
            movementState.SetMoveState(PlayerMovementState.MoveState.Attack1);
        else if (index == 2)
            movementState.SetMoveState(PlayerMovementState.MoveState.Attack2);
    }

    private void EndCombo()
    {
        movementState.enabled = true;
        movementState.SetMoveState(PlayerMovementState.MoveState.Idle);
    }
}
