using UnityEngine;

public class PlayerTouchRay : MonoBehaviour
{
    [SerializeField] Camera camera;
    [SerializeField] float raycastDistance;

    private void Update()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            if (Input.GetTouch(i).phase == TouchPhase.Began)
            {
                Ray ray = camera.ScreenPointToRay(Input.GetTouch(i).position);
                RaycastHit raycastHit;
                if (Physics.Raycast(ray, out raycastHit, raycastDistance))
                {
                    if (raycastHit.collider.CompareTag("Door"))
                    {
                        OpenDoors openDoors = raycastHit.collider.GetComponent<OpenDoors>();
                        openDoors.Open();
                    }
                    if (raycastHit.collider.CompareTag("Magazine"))
                    {
                        PickupMagazine pickupMagazine = raycastHit.collider.GetComponent<PickupMagazine>();
                        pickupMagazine.Pickup();
                    }
                }
            }
        }
    }
}
