using UnityEngine;

public class ScareDollTrigger : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip sfx;
    [SerializeField] Animation dollAnim;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") )
        {
            audioSource.PlayOneShot(sfx);
            dollAnim.Play();
        }
    }

}
