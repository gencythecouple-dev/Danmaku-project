using UnityEngine;

public class ProjectileCollision : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;

    private bool hasHit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy == null || !enemy.CanTakeDamage) return;

        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}