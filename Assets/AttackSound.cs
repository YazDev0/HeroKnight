using UnityEngine;

public class AttackSound : MonoBehaviour
{
    [SerializeField] private AudioClip attackClip;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttackSound()
    {
        audioSource.PlayOneShot(attackClip);
    }
}
