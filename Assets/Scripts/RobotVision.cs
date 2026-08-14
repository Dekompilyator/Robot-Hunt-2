using UnityEngine;

public class RobotVision : MonoBehaviour
{
    [SerializeField] AI_Robot robot;
    [SerializeField] LayerMask layerMask;
    public bool isNoticedPlayer = false;
    public bool IseePlayerRightNow = false;
    public bool isAlertedRobot = false;

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & layerMask) != 0)
        {
            isNoticedPlayer = true;
            IseePlayerRightNow = true;

            if (!isAlertedRobot)
            {
                robot.AlertRobot();
                isAlertedRobot = true;
            }
        }
        else
        {
            IseePlayerRightNow = false;
        }
    }
}
