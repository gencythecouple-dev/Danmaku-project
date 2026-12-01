using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BombBlast : MonoBehaviour
{
    private SpriteRenderer sprite;
    private Color baseColor;
    private float spriteWidth = 1f;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        baseColor = sprite.color;
        if (sprite.sprite != null) spriteWidth = sprite.sprite.bounds.size.x;
        transform.localScale = Vector3.zero;
    }

    public void SetState(Vector2 center, float radius, float progress)
    {
        transform.position = center;
        transform.localScale = Vector3.one * (radius * 2f / spriteWidth);

        Color color = baseColor;
        color.a = baseColor.a * (1f - progress);
        sprite.color = color;
    }
}