using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitboxGlow : MonoBehaviour
{
    [SerializeField] private Sprite customSprite;
    [SerializeField] private Color outerColor = new Color(1f, 0.35f, 0.45f, 0.55f);
    [SerializeField] private Color innerColor = new Color(1f, 0.85f, 0.9f, 0.9f);
    [SerializeField, Min(0.1f)] private float outerDiameter = 1.1f;
    [SerializeField, Min(0.05f)] private float innerDiameter = 0.5f;
    [SerializeField, Min(0.1f)] private float fadeSpeed = 12f;
    [SerializeField, Min(0f)] private float pulseSpeed = 1.6f;
    [SerializeField, Range(0f, 0.5f)] private float pulseAmount = 0.12f;

    private static Sprite generatedSprite;

    private SpriteRenderer orb;
    private SpriteRenderer outer;
    private SpriteRenderer inner;
    private float baseWidth;
    private float strength;

    private void Awake()
    {
        orb = GetComponent<SpriteRenderer>();

        Sprite sprite = customSprite != null ? customSprite : GeneratedSprite();
        baseWidth = Mathf.Max(0.0001f, sprite.bounds.size.x);

        outer = CreateLayer("GlowOuter", sprite, -2);
        inner = CreateLayer("GlowInner", sprite, -1);
    }

    private void LateUpdate()
    {
        strength = Mathf.MoveTowards(strength, orb.enabled ? 1f : 0f, fadeSpeed * Time.deltaTime);

        float pulse = Mathf.Sin(Time.time * pulseSpeed * 2f * Mathf.PI) * pulseAmount;

        Apply(outer, outerColor, outerDiameter * (1f + pulse));
        Apply(inner, innerColor, innerDiameter * (1f - pulse));
    }

    private SpriteRenderer CreateLayer(string layerName, Sprite sprite, int orderOffset)
    {
        var child = new GameObject(layerName);
        child.transform.SetParent(transform, false);

        SpriteRenderer layer = child.AddComponent<SpriteRenderer>();
        layer.sprite = sprite;
        layer.sortingLayerID = orb.sortingLayerID;
        layer.sortingOrder = orb.sortingOrder + orderOffset;
        layer.enabled = false;
        return layer;
    }

    private void Apply(SpriteRenderer layer, Color color, float diameter)
    {
        float parentScale = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.x));
        layer.transform.localScale = Vector3.one * (diameter / (baseWidth * parentScale));

        color.a *= strength;
        layer.color = color;
        layer.enabled = strength > 0.001f;
    }

    private static Sprite GeneratedSprite()
    {
        if (generatedSprite != null) return generatedSprite;

        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Mathf.Sqrt((x - center) * (x - center) + (y - center) * (y - center)) / center;
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - distance), 2.2f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        generatedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        return generatedSprite;
    }
}