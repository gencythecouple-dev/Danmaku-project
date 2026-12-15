using UnityEngine;

public class BulletFlutter : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float flipsPerSecond = 1.6f;
    [SerializeField, Range(0.05f, 1f)] private float minWidth = 0.3f;
    [SerializeField, Range(0f, 30f)] private float wobbleDegrees = 12f;
    [SerializeField, Min(0.1f)] private float wobblesPerSecond = 2.5f;

    private Vector3 baseScale;
    private float offset;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        offset = Random.value * 10f;
    }

    private void Update()
    {
        float t = Time.time + offset;
        float flip = Mathf.Abs(Mathf.Cos(t * flipsPerSecond * Mathf.PI));
        float width = Mathf.Lerp(minWidth, 1f, flip);

        transform.localScale = new Vector3(baseScale.x * width, baseScale.y, baseScale.z);
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * wobblesPerSecond * Mathf.PI * 2f) * wobbleDegrees);
    }
}