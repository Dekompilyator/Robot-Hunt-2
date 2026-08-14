using UnityEngine;

public class ResetResolutionToDeviceDefault : MonoBehaviour
{
    private int defaultWidth;
    private int defaultHeight;

    private void Start()
    {
        defaultWidth = Screen.width;
        defaultHeight = Screen.height;
        Screen.SetResolution(defaultWidth, defaultHeight, Screen.fullScreen);
    }
}
