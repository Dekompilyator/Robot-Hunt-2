using UnityEngine;

public class PickupMagazine : MonoBehaviour
{
    [SerializeField] AudioClip sfx, wrong;
    [SerializeField] AudioSource audioSource;
    [SerializeField] GameObject toDestory;
    [SerializeField] GameCollectabelsCounter collectabelsCounter;
    [SerializeField] MessagesText messagesText;
    public void Pickup()
    {

        if (collectabelsCounter.magazineCount < 3)
        {
            audioSource.PlayOneShot(sfx);
            collectabelsCounter.magazineCount++;
            collectabelsCounter.updateDisplay();
            toDestory.SetActive(false);
        }
        else
        {
            audioSource.PlayOneShot(wrong);
            messagesText.DisplayMessage("AmmunitionPickup");
        }
    }
}
