using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FixedAspectCamera : MonoBehaviour
{
    [SerializeField] private float targetWidth = 4f;
    [SerializeField] private float targetHeight = 3f;

    private Camera gameCamera;
    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        gameCamera = GetComponent<Camera>();
        CreateBackdropCamera();
        Apply();
    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Apply();
    }

    private void CreateBackdropCamera()
    {
        GameObject backdrop = new GameObject("Letterbox Backdrop");
        backdrop.transform.SetParent(transform, false);

        Camera cam = backdrop.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.cullingMask = 0;
        cam.depth = gameCamera.depth - 10f;
    }

    private void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float target = targetWidth / targetHeight;
        float window = (float)Screen.width / Screen.height;
        Rect rect = new Rect(0f, 0f, 1f, 1f);

        if (window > target)
        {
            rect.width = target / window;
            rect.x = (1f - rect.width) * 0.5f;
        }
        else if (window < target)
        {
            rect.height = window / target;
            rect.y = (1f - rect.height) * 0.5f;
        }

        gameCamera.rect = rect;
    }
}