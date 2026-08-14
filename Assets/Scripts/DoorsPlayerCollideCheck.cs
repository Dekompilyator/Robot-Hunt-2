using UnityEngine;

public class DoorsPlayerCollideCheck : MonoBehaviour
{
    public bool isInCollider = false;
    BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isInCollider = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isInCollider = false;
            boxCollider.isTrigger = false;
        }
    }
}
