using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private PlayerProjectile projectilePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField, Min(0.01f)] private float fireInterval = 0.1f;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float projectileLifetime = 1.5f;

    private float nextFireTime;

    private void Awake()
    {
        if (projectilePrefab == null) Debug.LogError("PlayerShooter: Projectile Prefab is not assigned.", this);
        if (spawnPoint == null) Debug.LogError("PlayerShooter: Spawn Point is not assigned.", this);
    }

    private void OnEnable()
    {
        nextFireTime = Time.time;
    }

    private void Update()
    {
        if (Time.time < nextFireTime) return;

        Fire();
        nextFireTime = Time.time + fireInterval;
    }

    private void Fire()
    {
        if (projectilePrefab == null || spawnPoint == null) return;

        PlayerProjectile projectile = Instantiate(projectilePrefab, spawnPoint.position, Quaternion.identity);
        projectile.Initialize(Vector2.up, projectileSpeed, projectileLifetime);
    }
}