using System.Collections.Generic;
using UnityEngine;

public struct BulletMotion
{
    public float speed;
    public float endSpeed;
    public float slowTime;
    public float redirectAfter;
    public float redirectSpeed;
    public float redirectRamp;
}

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    private static readonly List<EnemyBullet> active = new List<EnemyBullet>();

    private Rigidbody2D body;
    private BulletMotion motion;
    private Vector2 direction;
    private float age;
    private float redirectStartAge;
    private float redirectFromSpeed;
    private bool dynamicMotion;
    private bool redirected;
    private bool grazeArmed;
    private bool grazeSpent;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    private void FixedUpdate()
    {
        if (!dynamicMotion) return;

        age += Time.fixedDeltaTime;

        if (motion.redirectAfter > 0f && !redirected && age >= motion.redirectAfter) Redirect();

        body.linearVelocity = direction * CurrentSpeed();
    }

    public void Initialize(Vector2 moveDirection, float speed)
    {
        Initialize(moveDirection, new BulletMotion { speed = speed });
    }

    public void Initialize(Vector2 moveDirection, BulletMotion bulletMotion)
    {
        direction = moveDirection.normalized;
        motion = bulletMotion;
        age = 0f;
        redirected = false;
        grazeArmed = false;
        grazeSpent = false;
        dynamicMotion = motion.slowTime > 0f || motion.redirectAfter > 0f;
        body.linearVelocity = direction * motion.speed;
    }

    public void ArmGraze()
    {
        if (!grazeSpent) grazeArmed = true;
    }

    public bool ConsumeGraze()
    {
        if (!grazeArmed || grazeSpent) return false;

        grazeArmed = false;
        grazeSpent = true;
        return true;
    }

    public void CancelGraze()
    {
        grazeArmed = false;
        grazeSpent = true;
    }

    public static void ClearAll()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            active[i].CancelGraze();
            ObjectPooler.Release(active[i].gameObject);
        }
    }

    public static void ClearWithin(Vector2 center, float radius)
    {
        float sqrRadius = radius * radius;

        for (int i = active.Count - 1; i >= 0; i--)
        {
            Vector2 offset = (Vector2)active[i].transform.position - center;
            if (offset.sqrMagnitude > sqrRadius) continue;

            active[i].CancelGraze();
            ObjectPooler.Release(active[i].gameObject);
        }
    }

    private float SlowedSpeed()
    {
        if (motion.slowTime <= 0f) return motion.speed;
        return Mathf.Lerp(motion.speed, motion.endSpeed, Mathf.Clamp01(age / motion.slowTime));
    }

    private float CurrentSpeed()
    {
        if (!redirected) return SlowedSpeed();

        float t = Mathf.Clamp01((age - redirectStartAge) / Mathf.Max(0.01f, motion.redirectRamp));
        return Mathf.Lerp(redirectFromSpeed, motion.redirectSpeed, t);
    }

    private void Redirect()
    {
        redirected = true;
        redirectStartAge = age;
        redirectFromSpeed = SlowedSpeed();

        PlayerTarget target = PlayerTarget.Current;
        if (target == null) return;

        Vector2 toTarget = target.Position - (Vector2)transform.position;
        if (toTarget.sqrMagnitude > 0.0001f) direction = toTarget.normalized;
    }
}