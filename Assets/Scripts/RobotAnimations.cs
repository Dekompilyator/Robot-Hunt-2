using UnityEngine;

public class RobotAnimations : MonoBehaviour
{
    [SerializeField] Animation robotAnim;
    [SerializeField] AnimationClip idle, shoot, patrol, movePulemetup, movePulemetdown;

    public void playPatrool()
    {
        robotAnim.clip = patrol;
        robotAnim.Play();
    }
    public void playIdle()
    {
        robotAnim.clip = idle;
        robotAnim.Play();
    }
    public void playPulemetUp()
    {
        robotAnim.clip = movePulemetup;
        robotAnim.Play();
    }
    public void playPulemetDown()
    {
        robotAnim.clip = movePulemetdown;
        robotAnim.Play();
    }
    public void playShoot()
    {
        robotAnim.clip = shoot;
        robotAnim.Play();
    }


}
