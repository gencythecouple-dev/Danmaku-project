using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class ItemDropper : MonoBehaviour
{
    [SerializeField] private GameObject pointItemPrefab;
    [SerializeField, Range(0f, 100f)] private float pointDropPercent = 100f;
    [SerializeField] private GameObject lifeItemPrefab;
    [SerializeField, Range(0f, 100f)] private float lifeDropPercent = 0.5f;
    [SerializeField] private bool alwaysDropsLife;
    [SerializeField, Min(0f)] private float scatter = 0.3f;

    private EnemyHealth health;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
    }

    private void OnDied()
    {
        if (pointItemPrefab != null && Roll(pointDropPercent)) Drop(pointItemPrefab);

        if (lifeItemPrefab == null) return;

        float chance = lifeDropPercent * GameDifficulty.LifeDropMultiplier;
        if (alwaysDropsLife || Roll(chance)) Drop(lifeItemPrefab);
    }

    private static bool Roll(float percent)
    {
        return Random.value * 100f < percent;
    }

    private void Drop(GameObject prefab)
    {
        Vector2 offset = Random.insideUnitCircle * scatter;
        Instantiate(prefab, (Vector2)transform.position + offset, Quaternion.identity);
    }
}