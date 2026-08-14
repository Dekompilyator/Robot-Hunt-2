using UnityEngine;

public class CameraMaxCull : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private float maxDistance;

    void Start()
    {
        camera = GetComponent<Camera>();

        float[] distances = new float[32];
        for (int i = 0; i < distances.Length; i++)
        {
            distances[i] = maxDistance;
        }

        camera.layerCullDistances = distances;
    }
}
