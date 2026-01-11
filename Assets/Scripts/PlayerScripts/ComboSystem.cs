using UnityEngine;
using System;
using System.Collections;

public class ComboSystem : MonoBehaviour
{
    public static event Action<int> OnComboAttack;
    public static event Action OnComboEnd;

    [Header("Combo Settings")]
    [SerializeField] private int maxCombo = 2;
    [SerializeField] private float attackDelay = 0.05f; // Delay ﬁ»·  ‰›Ì– «·÷—»…

    private int currentComboIndex = 0;
    private bool isAttacking = false;
    private bool bufferedInput = false;

    public void RegisterAttackInput()
    {
        if (isAttacking)
        {
            bufferedInput = true; // ‰Œ“‰ «·÷€ÿ…
            return;
        }

        StartCoroutine(TriggerAttack(currentComboIndex + 1));
    }

    private IEnumerator TriggerAttack(int attackIndex)
    {
        isAttacking = true;
        currentComboIndex = attackIndex;

        yield return new WaitForSeconds(attackDelay);

        OnComboAttack?.Invoke(currentComboIndex);

        // ‰‰ Ÿ— „œ… «·√‰Ì„Ì‘‰ √Ê Ì„ﬂ‰  ⁄œÌ·Â« Õ”» Animation Event
        float attackDuration = GetAttackDuration(currentComboIndex);
        yield return new WaitForSeconds(attackDuration);

        isAttacking = false;

        if (bufferedInput && currentComboIndex < maxCombo)
        {
            bufferedInput = false;
            StartCoroutine(TriggerAttack(currentComboIndex + 1));
        }
        else
        {
            currentComboIndex = 0;
            OnComboEnd?.Invoke();
        }
    }

    private float GetAttackDuration(int attackIndex)
    {
        // Ì„ﬂ‰ ÷»ÿ «·Êﬁ  Õ”» ﬂ· ÂÃÊ„ √Ê —»ÿÂ »‹ Animation Events
        if (attackIndex == 1) return 0.35f;
        if (attackIndex == 2) return 0.4f;
        return 0.35f;
    }
}
