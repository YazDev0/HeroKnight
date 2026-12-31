using UnityEngine;
using UnityEngine.Events;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private ComboSystem comboSystem;
    public UnityEvent OnAttack;

    void Update()
    {
        if (Time.timeScale > 0 && Input.GetKeyDown(KeyCode.J))
        {
            comboSystem.RegisterAttackInput();
            OnAttack?.Invoke();
        }
    }
}
