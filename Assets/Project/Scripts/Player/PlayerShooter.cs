using UnityEngine;

[System.Serializable]
public struct ShotLane
{
    public float xOffset;
    [Range(-45f, 45f)] public float angle;
}

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private PlayerProjectile projectilePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private PlayerController controller;
    [SerializeField, Min(0.01f)] private float fireInterval = 0.1f;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float projectileLifetime = 1.5f;

    [SerializeField] private ShotLane[] normalLanes =
    {
        new ShotLane { xOffset = -0.35f, angle = -10f },
        new ShotLane { xOffset = 0f, angle = 0f },
        new ShotLane { xOffset = 0.35f, angle = 10f }
    };

    [SerializeField] private ShotLane[] focusLanes =
    {
        new ShotLane { xOffset = -0.25f, angle = 0f },
        new ShotLane { xOffset = 0f, angle = 0f },
        new ShotLane { xOffset = 0.25f, angle = 0f }
    };

    private float nextFireTime;

    private void Awake()
    {
        if (controller == null) controller = GetComponent<PlayerController>();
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

        bool focused = controller != null && controller.IsFocused;
        ShotLane[] lanes = focused ? focusLanes : normalLanes;

        foreach (ShotLane lane in lanes)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, -lane.angle);
            Vector3 position = spawnPoint.position + Vector3.right * lane.xOffset;

            PlayerProjectile projectile = ObjectPooler.Get(projectilePrefab, position, rotation);
            projectile.Initialize(rotation * Vector3.up, projectileSpeed, projectileLifetime);
        }
    }
}