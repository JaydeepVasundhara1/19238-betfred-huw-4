using UnityEngine;

[ExecuteAlways]   // <-- makes it run in Game view AND Editor
public class CameraFitWidth : MonoBehaviour
{
    public float targetWidth = 9f; // world units you want visible horizontally

    private Camera cam;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (cam == null || !cam.orthographic)
            return;

        float screenAspect = (float)Screen.width / Screen.height;

        // Orthographic size is half the vertical world units visible
        float orthoSize = targetWidth / (2f * screenAspect);

        cam.orthographicSize = orthoSize;
    }
}
