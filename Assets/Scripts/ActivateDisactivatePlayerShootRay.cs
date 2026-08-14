using UnityEngine;

public class ActivateDisactivatePlayerShootRay : MonoBehaviour
{
    [SerializeField] GameObject target;

    public void Activate()
    {
        target.SetActive(true);
    }
    public void DisActivate()
    {
        target.SetActive(false);
    }
}
