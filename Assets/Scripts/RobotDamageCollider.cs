using UnityEngine;

public class RobotDamageCollider : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            print("damaging player");
        }
    }
}
