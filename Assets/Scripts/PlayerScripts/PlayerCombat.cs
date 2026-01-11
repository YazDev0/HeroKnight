using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerMovementState movementState;

    [Header("Attack Settings")]
    [SerializeField] private float attack1Duration = 0.35f;
    [SerializeField] private float attack2Duration = 0.4f;
    [SerializeField] private float comboWindow = 0.5f;

    private bool isAttacking;
    private bool waitingForCombo;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            HandleAttackInput();
        }
    }

    private void HandleAttackInput()
    {
        if (!isAttacking)
        {
            StartCoroutine(Attack1());
        }
        else if (waitingForCombo)
        {
            StartCoroutine(Attack2());
        }
    }

    private IEnumerator Attack1()
    {
        isAttacking = true;
        waitingForCombo = false;

        movementState.enabled = false; // 🔴 إيقاف الحركة
        movementState.SetMoveState(PlayerMovementState.MoveState.Attack1);

        yield return new WaitForSeconds(attack1Duration);

        waitingForCombo = true;

        yield return new WaitForSeconds(comboWindow);

        if (waitingForCombo)
        {
            EndAttack();
        }
    }

    private IEnumerator Attack2()
    {
        waitingForCombo = false;

        movementState.SetMoveState(PlayerMovementState.MoveState.Attack2);

        yield return new WaitForSeconds(attack2Duration);

        EndAttack();
    }

    private void EndAttack()
    {
        isAttacking = false;
        waitingForCombo = false;

        movementState.enabled = true; // 🟢 إعادة الحركة
        movementState.SetMoveState(PlayerMovementState.MoveState.Idle);
    }
}
