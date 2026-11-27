using UnityEngine;

public enum ShotPattern
{
    Aimed,
    Spread
}

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField, Min(0.1f)] private float bulletSpeed = 5f;
    [SerializeField] private ShotPattern pattern = ShotPattern.Aimed;
    [SerializeField, Range(2, 9)] private int spreadCount = 5;
    [SerializeField, Range(1f, 45f)] private float spreadStepAngle = 12f;

    private void Awake()
    {
        if (bulletPrefab == null) Debug.LogError("EnemyShooter: Bullet Prefab is not assigned.", this);
        if (muzzle == null) muzzle = transform;
    }

    public void FireAtTarget()
    {
        Vector2 direction = AimDirection();

        if (pattern == ShotPattern.Spread) FireSpread(direction, spreadCount, spreadStepAngle);
        else Fire(direction);
    }

    public void Fire(Vector2 direction)
    {
        if (bulletPrefab == null) return;

        EnemyBullet bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
        bullet.Initialize(direction, bulletSpeed);
    }

    public void FireSpread(Vector2 direction, int count, float stepAngle)
    {
        float startAngle = -(count - 1) * stepAngle * 0.5f;

        for (int i = 0; i < count; i++)
        {
            Vector2 rotated = Quaternion.Euler(0f, 0f, startAngle + i * stepAngle) * direction;
            Fire(rotated);
        }
    }

    private Vector2 AimDirection()
    {
        PlayerTarget target = PlayerTarget.Current;
        if (target == null) return Vector2.down;

        Vector2 toTarget = target.Position - (Vector2)muzzle.position;
        return toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector2.down;
    }
}