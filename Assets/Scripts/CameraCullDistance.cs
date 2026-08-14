using UnityEngine;

public class CameraCullDistance : MonoBehaviour
{
    [SerializeField] private float cullDistance;
    [SerializeField] private Camera camera;

    private float[] layerCullDistances;

    private void Start()
    {
        camera = GetComponent<Camera>();
        layerCullDistances = new float[32];
        for (int i = 0; i < layerCullDistances.Length; i++)
        {
            layerCullDistances[i] = cullDistance;
        }

        camera.layerCullDistances = layerCullDistances;
    }
}
