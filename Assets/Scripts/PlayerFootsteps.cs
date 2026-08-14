using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] GameObject footObj;
    public void playFoot(float joystickMagnitude)
    {
        footObj.SetActive(true);
        audioSource.pitch = joystickMagnitude;
    }
    public void disableFoot()
    {
        footObj.SetActive(false);
    }
}
