using UnityEngine;

[RequireComponent(typeof(EnemyBullet))]
public class EnemyBulletCollision : MonoBehaviour
{
    private EnemyBullet bullet;

    private void Awake()
    {
        bullet = GetComponent<EnemyBullet>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GrazeZone graze = other.GetComponent<GrazeZone>();

        if (graze != null)
        {
            graze.OnBulletEntered(bullet);
            return;
        }

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsHitbox(other)) return;
        if (!player.TryTakeHit()) return;

        bullet.CancelGraze();
        ObjectPooler.Release(gameObject);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        GrazeZone graze = other.GetComponent<GrazeZone>();
        if (graze != null) graze.OnBulletExited(bullet);
    }
}