using UnityEngine;

public class DespawnOutsideBounds : MonoBehaviour
{
    [SerializeField] private PlayfieldBounds playfield;
    [SerializeField] private Renderer sizeSource;
    [SerializeField] private bool despawnAbove;
    [SerializeField] private bool despawnBelow = true;
    [SerializeField] private bool despawnLeft;
    [SerializeField] private bool despawnRight;
    [SerializeField, Min(0f)] private float margin;

    private void Awake()
    {
        if (sizeSource == null) sizeSource = GetComponentInChildren<Renderer>();
    }

    private void LateUpdate()
    {
        if (playfield == null) playfield = PlayfieldBounds.Current;
        if (playfield == null) return;

        Rect field = playfield.Bounds;
        Vector2 min = transform.position;
        Vector2 max = min;

        if (sizeSource != null)
        {
            Bounds extent = sizeSource.bounds;
            min = extent.min;
            max = extent.max;
        }

        bool outside =
            (despawnBelow && max.y < field.yMin - margin) ||
            (despawnAbove && min.y > field.yMax + margin) ||
            (despawnLeft && max.x < field.xMin - margin) ||
            (despawnRight && min.x > field.xMax + margin);

        if (outside) ObjectPooler.Release(gameObject);
    }
}