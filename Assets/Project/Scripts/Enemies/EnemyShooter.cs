using UnityEngine;

public enum ShotPattern
{
    Aimed,
    Spread,
    Radial
}

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField, Min(0.1f)] private float bulletSpeed = 5f;
    [SerializeField] private ShotPattern pattern = ShotPattern.Aimed;
    [SerializeField, Range(2, 9)] private int spreadCount = 5;
    [SerializeField, Range(1f, 45f)] private float spreadStepAngle = 12f;
    [SerializeField, Range(2, 24)] private int radialCount = 12;
    [SerializeField, Range(-45f, 45f)] private float radialRotationStep = 0f;

    private float radialAngle;

    private void Awake()
    {
        if (bulletPrefab == null) Debug.LogError("EnemyShooter: Bullet Prefab is not assigned.", this);
        if (muzzle == null) muzzle = transform;
    }

    public void FireAtTarget()
    {
        switch (pattern)
        {
            case ShotPattern.Spread:
                FireSpread(AimDirection(), spreadCount, spreadStepAngle);
                break;

            case ShotPattern.Radial:
                FireRadial(radialCount, radialAngle);
                radialAngle = (radialAngle + radialRotationStep) % 360f;
                break;

            default:
                Fire(AimDirection());
                break;
        }
    }

    public void Fire(Vector2 direction)
    {
        Fire(direction, new BulletMotion { speed = bulletSpeed });
    }

    public void Fire(Vector2 direction, BulletMotion motion)
    {
        if (bulletPrefab == null) return;
        if (motion.speed <= 0f) motion.speed = bulletSpeed;

        EnemyBullet bullet = ObjectPooler.Get(bulletPrefab, muzzle.position, Quaternion.identity);
        bullet.Initialize(direction, motion);
    }

    public void FireSpread(Vector2 direction, int count, float stepAngle)
    {
        FireSpread(direction, count, stepAngle, new BulletMotion { speed = bulletSpeed });
    }

    public void FireSpread(Vector2 direction, int count, float stepAngle, BulletMotion motion)
    {
        float startAngle = -(count - 1) * stepAngle * 0.5f;

        for (int i = 0; i < count; i++)
        {
            Vector2 rotated = Quaternion.Euler(0f, 0f, startAngle + i * stepAngle) * direction;
            Fire(rotated, motion);
        }
    }

    public void FireRadial(int count, float startAngle)
    {
        FireRadial(count, startAngle, new BulletMotion { speed = bulletSpeed });
    }

    public void FireRadial(int count, float startAngle, BulletMotion motion)
    {
        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float radians = (startAngle + i * step) * Mathf.Deg2Rad;
            Fire(new Vector2(Mathf.Sin(radians), -Mathf.Cos(radians)), motion);
        }
    }

    public Vector2 AimDirection()
    {
        PlayerTarget target = PlayerTarget.Current;
        if (target == null) return Vector2.down;

        Vector2 toTarget = target.Position - (Vector2)muzzle.position;
        return toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector2.down;
    }
}