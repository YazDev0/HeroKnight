using System;
using UnityEngine;

public class ComboSystem : MonoBehaviour
{
    public event Action<int> OnComboAttack;
    public event Action OnComboEnd;
    public event Action<int> OnAttackEvent;
    public event Action OnSwingEnd;

    [SerializeField, Range(1, 2)] private int maxCombo = 2;
    [SerializeField, Min(0)] private float followUpWindow = 0.15f;

    private int swing;
    private bool buffered;
    private bool struck;
    private float followUpUntil = -1f;
    private float timeout;

    public bool IsAttacking => swing != 0;

    public void RegisterAttackInput()
    {
        if (!isActiveAndEnabled || Time.timeScale <= 0) return;
        if (IsAttacking)
        {
            // Keep one press, even when the player taps repeatedly.
            buffered = true;
            return;
        }

        StartSwing(maxCombo > 1 && Time.time <= followUpUntil ? 2 : 1);
    }

    private void StartSwing(int index)
    {
        swing = index;
        buffered = struck = false;
        followUpUntil = -1f;
        timeout = Time.time + 1f;
        OnComboAttack?.Invoke(swing);
    }

    // Called by both clips, at sword contact and at the recovery frame.
    public void AttackEvent()
    {
        if (!IsAttacking || struck || Time.timeScale <= 0) return;
        struck = true;
        OnAttackEvent?.Invoke(swing);
    }

    public void EndComboEvent()
    {
        if (!IsAttacking) return;

        OnSwingEnd?.Invoke();
        bool canChain = swing == 1 && maxCombo > 1;
        if (buffered)
        {
            StartSwing(canChain ? 2 : 1);
            return;
        }

        swing = 0;
        followUpUntil = canChain ? Time.time + followUpWindow : -1f;
        OnComboEnd?.Invoke();
    }

    private void Update()
    {
        // An interrupted or replaced animation may never send its end event.
        if (IsAttacking && Time.time >= timeout) CancelCombo();
    }

    private void OnDisable() => CancelCombo();

    private void CancelCombo()
    {
        followUpUntil = -1f;
        buffered = struck = false;
        if (!IsAttacking) return;
        swing = 0;
        OnSwingEnd?.Invoke();
        OnComboEnd?.Invoke();
    }
}
