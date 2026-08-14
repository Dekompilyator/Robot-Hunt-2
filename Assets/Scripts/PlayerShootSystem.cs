using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerShootSystem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    protected int PointerId;
    public bool Pressed;
    [SerializeField] PlayerGunAnimations gunAnimations;
    [SerializeField] GameObject shootLoop;
    [SerializeField] AudioClip shootEnd, emptyGun;
    [SerializeField] AudioSource audioSource, publicSFX;

    [SerializeField] GameCollectabelsCounter collectabelsCounter;
    [SerializeField] PlayerGunReload gunReload;
    public float reduceShellsFrequency;
    public bool isOutOfShells = false;

    [SerializeField] GameObject shootRay;
    [SerializeField] ParticleSystem sparksSystem;
    public bool isStartedSparksAnim = false;

    bool startedShootAnim = false;
    bool isPlayedEndShootSfx = true;
    public bool canPress = true;
    private float shootCooldown;

    public bool isReloading = false;

    void Update()
    {
        if (Pressed && canPress)
        {
            isReloading = false;
            gunAnimations.isShooting = true;
            isPlayedEndShootSfx = false;

            shootCooldown -= Time.deltaTime;

            sparksSystem.Play();
            sparksSystem.loop = true;
            shootRay.SetActive(true);

            isStartedSparksAnim = true;

            if (shootCooldown <= 0f)
            {
                collectabelsCounter.shellsCount--;
                collectabelsCounter.updateDisplay();

                if (collectabelsCounter.shellsCount == 0 && !isReloading)
                {
                    sparksSystem.loop = false;
                    shootRay.SetActive(false);
                    isReloading = true;
                    gunReload.Reload();
                    canPress = false;
                }

                shootCooldown = reduceShellsFrequency;
            }

            if (!startedShootAnim)
            {
                shootLoop.SetActive(true);
                startedShootAnim = true;
                gunAnimations.playShoot();
            }
        }
        else
        {
            isStartedSparksAnim = false;
            shootRay.SetActive(false);
            sparksSystem.loop = false;


            shootLoop.SetActive(false);
            if (!isPlayedEndShootSfx)
            {
                isReloading = false;
                isPlayedEndShootSfx = true;
                audioSource.PlayOneShot(shootEnd);
            }

            startedShootAnim = false;
            gunAnimations.isShooting = false;
            shootCooldown = 0f;
        }
    }



    public void OnPointerDown(PointerEventData eventData)
    {
        Pressed = true;
        if (isOutOfShells)
        {
            publicSFX.PlayOneShot(emptyGun);
        }
        PointerId = eventData.pointerId;
    }


    public void OnPointerUp(PointerEventData eventData)
    {
        Pressed = false;

        if (collectabelsCounter.shellsCount == 0 && !isReloading)
        {
            isStartedSparksAnim = false;
            sparksSystem.loop = false;
            shootRay.SetActive(false);
            isReloading = true;
            gunReload.Reload();
            canPress = false;
        }
    }


}
