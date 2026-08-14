using UnityEngine;

public class ItemPhysicsOperations : MonoBehaviour
{
    [SerializeField] Rigidbody rigidbody;
    BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        boxCollider.isTrigger = false;
        rigidbody.isKinematic = true;
        rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
    }
}
