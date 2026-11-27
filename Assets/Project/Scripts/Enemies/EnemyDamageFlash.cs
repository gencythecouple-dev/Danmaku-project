using UnityEngine;

public class EnemyDamageFlash : MonoBehaviour
{
    [SerializeField] private EnemyHealth health;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.08f;
    [SerializeField] private Material flashMaterial;
    [SerializeField] private Color flashColor = Color.white;

    private Color originalColor;
    private Material originalMaterial;
    private float flashEndTime;
    private bool flashing;

    private void Awake()
    {
        if (health == null) Debug.LogError("EnemyDamageFlash: Health reference is not assigned.", this);
        if (spriteRenderer == null) Debug.LogError("EnemyDamageFlash: SpriteRenderer reference is not assigned.", this);
        if (spriteRenderer == null) return;

        originalColor = spriteRenderer.color;
        originalMaterial = spriteRenderer.sharedMaterial;
    }

    private void OnEnable()
    {
        if (health != null) health.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (health != null) health.Damaged -= OnDamaged;
        EndFlash();
    }

    private void Update()
    {
        if (!flashing || Time.time < flashEndTime) return;
        if (health != null && !health.IsAlive) return;

        EndFlash();
    }

    private void OnDamaged(int amount)
    {
        if (spriteRenderer == null) return;

        flashEndTime = Time.time + flashDuration;
        if (flashing) return;

        flashing = true;
        spriteRenderer.color = flashColor;

        if (flashMaterial != null)
            spriteRenderer.sharedMaterial = flashMaterial;
    }

    private void EndFlash()
    {
        if (!flashing || spriteRenderer == null) return;

        flashing = false;
        spriteRenderer.sharedMaterial = originalMaterial;
        spriteRenderer.color = originalColor;
    }
}