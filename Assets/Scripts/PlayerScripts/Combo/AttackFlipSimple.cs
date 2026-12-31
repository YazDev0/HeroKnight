using UnityEngine;

public class AttackFlipSimple : MonoBehaviour
{
    [Header("Right Direction")]
    public Vector3 rightPosition;
    public Vector3 rightScale = Vector3.one;

    [Header("Left Direction")]
    public Vector3 leftPosition;
    public Vector3 leftScale = Vector3.one;

    [SerializeField] private SpriteRenderer playerSprite;

    void LateUpdate() => ApplyFacing();

    public void ApplyFacing()
    {
        if (playerSprite == null) return;

        if (!playerSprite.flipX) // اللاعب يناظر يمين
        {
            transform.localPosition = rightPosition;
            transform.localScale = rightScale;
        }
        else // اللاعب يناظر يسار
        {
            transform.localPosition = leftPosition;
            transform.localScale = leftScale;
        }
    }
}
