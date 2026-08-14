using UnityEngine;

public class RobotShootSystem : MonoBehaviour
{
    [SerializeField] RobotShootCollider shootCollider;
    [SerializeField] AI_Robot robot;
    [SerializeField] RobotAnimations robotAnimations;
    [SerializeField] GameObject shootLoop;
    bool isStartedShootOperations = false;
    bool isStartedStopShootOperations = false;

    public void StartShooting()
    {
        robot.isShooting = true;
        robot.agent.isStopped = true;
        isStartedStopShootOperations = false;

        if (!isStartedShootOperations)
        {
            robotAnimations.playShoot();
            shootLoop.SetActive(true);
            isStartedShootOperations = true;
        }
    }

    public void StopShooting()
    {
        robot.isShooting = false;
        robot.agent.isStopped = false;
        isStartedShootOperations = false;

        if (!isStartedStopShootOperations)
        {
            robotAnimations.playPulemetDown();
            shootLoop.SetActive(false);
            isStartedStopShootOperations = true;
        }
    }
}
