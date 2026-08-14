using UnityEngine;

public class PlayerShotgunShootRay : MonoBehaviour
{
    [SerializeField] Transform sparks;
    public float farRay;
    [SerializeField] bool enableDebug = false;
    [SerializeField] LayerMask layerMask;
    RaycastHit hit;

    private void Update()
    {
        if (enableDebug)
        {
            Debug.DrawRay(transform.position, transform.forward * farRay);
        }

        if (Physics.Raycast(transform.position, transform.forward, out hit, farRay, layerMask))
        {
            sparks.gameObject.SetActive(true);
            sparks.position = hit.point;
            sparks.forward = hit.normal;
        }
    }
}
