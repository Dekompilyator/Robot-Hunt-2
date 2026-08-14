using UnityEngine;

public class RobotShootCollider : MonoBehaviour
{
    public bool isInRange = false;
    [SerializeField] RobotShootSystem shootSystem;
    [SerializeField] AI_Robot robot;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && robot.isChaseStarted)
        {
            isInRange = true;
            shootSystem.StartShooting();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && robot.isChaseStarted)
        {
            isInRange = false;
            shootSystem.StopShooting();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && robot.isChaseStarted)
        {
            isInRange = true;
            shootSystem.StartShooting();
        }
    }

}
