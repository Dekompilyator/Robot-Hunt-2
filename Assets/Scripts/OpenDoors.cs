using UnityEngine;

public class OpenDoors : MonoBehaviour
{
    [SerializeField] AudioClip openSfx;
    AudioSource audioSource;
    Animation animation;
    BoxCollider boxCollider;
    DoorsPlayerCollideCheck collideCheck;

    private void Start()
    {
        animation = GetComponent<Animation>();
        audioSource = GetComponent<AudioSource>();
        boxCollider = GetComponent<BoxCollider>();
        collideCheck = GetComponent<DoorsPlayerCollideCheck>();
    }

    public void Open()
    {
        this.tag = "Untagged";
        boxCollider.isTrigger = true;
        animation.Play();
        audioSource.PlayOneShot(openSfx);
        this.enabled = false;
    }

    public void CheckIfPlayerInCollider()
    {
        if (!collideCheck.isInCollider)
        {
            boxCollider.isTrigger = false;
        }
    }
}
