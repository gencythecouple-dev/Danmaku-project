using UnityEngine;

public class EnemyBulletCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsHitbox(other)) return;
        if (!player.TryTakeHit()) return;

        Destroy(gameObject);
    }
}