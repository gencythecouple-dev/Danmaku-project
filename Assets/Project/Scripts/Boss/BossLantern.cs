using System.Collections;
using UnityEngine;

public class BossLantern : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField, Min(0.1f)] private float fadeDuration = 1.2f;

    private Color litColor = Color.white;
    private Vector3 baseScale = Vector3.one;
    private Coroutine revealRoutine;
    private bool initialized;

    public bool IsLit { get; private set; } = true;
    public bool IsRevealed { get; private set; } = true;
    public Vector2 Position => transform.position;

    private void Awake()
    {
        Initialize();
    }

    public void SetPosition(Vector2 worldPosition)
    {
        transform.position = worldPosition;
    }

    public void Hide()
    {
        Initialize();

        if (revealRoutine != null) StopCoroutine(revealRoutine);
        revealRoutine = null;

        IsRevealed = false;
        transform.localPosition = Vector3.zero;
        transform.localScale = Vector3.zero;
        SetAlpha(0f);
    }

    public void Reveal(float duration)
    {
        Initialize();

        if (IsRevealed || !IsLit) return;

        IsRevealed = true;
        revealRoutine = StartCoroutine(RevealRoutine(Mathf.Max(0.05f, duration)));
    }

    public void Extinguish()
    {
        Initialize();

        if (!IsLit) return;

        IsLit = false;
        if (revealRoutine != null) StopCoroutine(revealRoutine);
        StartCoroutine(FadeOut());
    }

    private void Initialize()
    {
        if (initialized) return;

        initialized = true;
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null) litColor = sprite.color;
        baseScale = transform.localScale;
    }

    private void SetAlpha(float alpha)
    {
        if (sprite == null) return;

        Color color = litColor;
        color.a = alpha;
        sprite.color = color;
    }

    private IEnumerator RevealRoutine(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);

            transform.localScale = baseScale * Mathf.Lerp(0.2f, 1f, progress);
            SetAlpha(litColor.a * progress);

            yield return null;
        }

        transform.localScale = baseScale;
        SetAlpha(litColor.a);
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(litColor.a * (1f - Mathf.Clamp01(elapsed / fadeDuration)));
            yield return null;
        }

        gameObject.SetActive(false);
    }
}