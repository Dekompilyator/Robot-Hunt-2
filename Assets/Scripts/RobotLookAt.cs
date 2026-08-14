using UnityEngine;

public class RobotLookAt : MonoBehaviour
{
    [SerializeField] private Transform playerPos;
    public bool start = false;
    [SerializeField] private float rotationSpeed;

    private void Update()
    {
        if (start)
        {
            Vector3 direction = playerPos.position - transform.position;
            direction.y = 0;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
    }
}
