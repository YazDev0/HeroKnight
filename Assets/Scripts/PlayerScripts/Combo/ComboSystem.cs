using UnityEngine;
using System;
using System.Collections;

public class ComboSystem : MonoBehaviour
{
    public static event Action<int> OnComboAttack;   // حدث لتشغيل انيميشن الهجوم
    public static event Action OnComboEnd;          // حدث لنهاية الكومبو
    public static event Action<int> OnAttackEvent;  // ✅ حدث تنفيذ الهجوم فعليًا

    [Header("Combo Settings")]
    [SerializeField] private int maxCombo = 2;
    [SerializeField] private float attackDelay = 0.05f;

    private int currentComboIndex = 0;
    private bool isAttacking = false;
    private bool inputBuffered = false;

    public void RegisterAttackInput()
    {
        if (isAttacking)
        {
            inputBuffered = true; // نخزن الضغطة
            return;
        }

        StartNextAttack();
    }

    private void StartNextAttack()
    {
        currentComboIndex++;
        if (currentComboIndex > maxCombo)
            currentComboIndex = 1;

        StartCoroutine(TriggerAttack(currentComboIndex));
    }

    private IEnumerator TriggerAttack(int attackIndex)
    {
        isAttacking = true;

        yield return new WaitForSeconds(attackDelay);

        // 🔹 تشغيل الانيميشن
        OnComboAttack?.Invoke(attackIndex);

        // ✅ تنتظر Animation Event لتنفيذ الضربة
        float attackDuration = GetAttackDuration(attackIndex);
        yield return new WaitForSeconds(attackDuration);

        isAttacking = false;

        if (inputBuffered)
        {
            inputBuffered = false;
            StartNextAttack();
        }
    }

    private float GetAttackDuration(int attackIndex)
    {
        if (attackIndex == 1) return 0.35f;
        if (attackIndex == 2) return 0.4f;
        return 0.35f;
    }

    // Animation Event: عند الوقت اللي تبغى تنفيذ الضربة فيه
    public void AttackEvent()
    {
        OnAttackEvent?.Invoke(currentComboIndex);
    }

    // Animation Event (آخر ضربة فقط)
    public void EndComboEvent()
    {
        currentComboIndex = 0;
        isAttacking = false;
        inputBuffered = false;
        OnComboEnd?.Invoke();
    }
}
