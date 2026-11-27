using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BombBlast : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float endScale = 12f;

    private SpriteRenderer sprite;
    private Color baseColor;
    private float duration;
    private float startTime;
    private bool playing;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        baseColor = sprite.color;
        transform.localScale = Vector3.zero;
    }

    public void Play(float lifetime)
    {
        duration = lifetime;
        startTime = Time.time;
        playing = true;
    }

    private void Update()
    {
        if (!playing) return;

        float t = (Time.time - startTime) / duration;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        transform.localScale = Vector3.one * (endScale * t);

        Color color = baseColor;
        color.a = baseColor.a * (1f - t);
        sprite.color = color;
    }
}