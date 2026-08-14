using UnityEngine;

public class PlayerGunReload : MonoBehaviour
{
    [SerializeField] PlayerGunAnimations gunAnimations;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip sfx, emptySfx;

    [SerializeField] GameCollectabelsCounter collectabelsCounter;
    [SerializeField] PlayerShootSystem shootButton;
    public void Reload()
    {
        if (collectabelsCounter.magazineCount > 0)
        {
            shootButton.canPress = false;
            shootButton.isOutOfShells = false;

            gunAnimations.isReloading = true;
            gunAnimations.playReload();
        }
        else
        {
            shootButton.isOutOfShells = true;
            audioSource.PlayOneShot(emptySfx);
        }
    }

    public void FinishedReloading()
    {
        gunAnimations.isReloading = false;

        shootButton.canPress = true;
    }

    public void UpdateScore()
    {
        audioSource.PlayOneShot(sfx);
        collectabelsCounter.magazineCount--;
        collectabelsCounter.shellsCount = 50;
        collectabelsCounter.updateDisplay();
    }
}
