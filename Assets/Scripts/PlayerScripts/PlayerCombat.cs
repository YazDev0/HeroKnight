using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private ComboSystem comboSystem;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            comboSystem.RegisterAttackInput();
        }
    }
}
