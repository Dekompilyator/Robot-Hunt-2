using UnityEngine;

public class PlayerGunAnimations : MonoBehaviour
{
    [SerializeField] Animation gunAnim;
    [SerializeField] AnimationClip gunRun, gunIdle, gunShoot, gunReload;
    public bool isShooting = false;
    public bool isReloading = false;


    public void playIdle()
    {
        if (!isReloading && !isShooting)
        {
            gunAnim.clip = gunIdle;
            gunAnim.Play();
        }
    }
    public void playWalk(float JoystickMagnitude)
    {
        if (!isReloading && !isShooting)
        {
            gunAnim["GunRunAnim"].speed = JoystickMagnitude;
            gunAnim.clip = gunRun;
            gunAnim.Play();
        }
    }

    public void playShoot()
    {
        gunAnim.clip = gunShoot;
        gunAnim.Play();
    }
    public void playReload()
    {
        gunAnim.clip = gunReload;
        gunAnim.Play();
    }
}
