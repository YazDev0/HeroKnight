using UnityEngine;
using UnityEngine.Events;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private ComboSystem comboSystem;
    public UnityEvent OnAttack;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            comboSystem.RegisterAttackInput();
            OnAttack?.Invoke();
        }
    }
}
