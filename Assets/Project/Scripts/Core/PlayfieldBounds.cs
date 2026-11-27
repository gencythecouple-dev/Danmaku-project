using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlayfieldBounds : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField, Range(0.1f, 1f)] private float playfieldWidthFraction = 0.7f;

    public static PlayfieldBounds Current { get; private set; }

    public Rect Bounds => Calculate(targetCamera);

    public Rect GetMovementBounds(float margin)
    {
        return GetMovementBounds(new Vector2(margin, margin));
    }

    public Rect GetMovementBounds(Vector2 extents)
    {
        Rect rect = Bounds;
        float width = Mathf.Max(0f, rect.width - extents.x * 2f);
        float height = Mathf.Max(0f, rect.height - extents.y * 2f);
        return new Rect(rect.xMin + extents.x, rect.yMin + extents.y, width, height);
    }

    private void Awake()
    {
        Current = this;
        if (targetCamera == null) targetCamera = Camera.main;
    }

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    private Rect Calculate(Camera cam)
    {
        if (cam == null) return default;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector2 center = cam.transform.position;

        float left = center.x - halfWidth;
        float bottom = center.y - halfHeight;
        return new Rect(left, bottom, halfWidth * 2f * playfieldWidthFraction, halfHeight * 2f);
    }

    private void OnDrawGizmos()
    {
        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null) return;

        Rect field = Calculate(cam);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(field.center, field.size);

        float halfWidth = cam.orthographicSize * cam.aspect;
        Vector2 center = cam.transform.position;
        float hudLeft = field.xMax;
        float hudRight = center.x + halfWidth;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            new Vector2((hudLeft + hudRight) * 0.5f, field.center.y),
            new Vector2(hudRight - hudLeft, field.height));
    }
}