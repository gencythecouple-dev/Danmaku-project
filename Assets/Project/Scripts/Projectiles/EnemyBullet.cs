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
    public float swayAmplitude;
    public float swayFrequency;
    public float swayPhase;
    public bool orientToVelocity;
    public bool prayerMode;
    public Vector2 launchTarget;
    public float launchTime;
    public float launchArc;
    public float hangTime;
    public float dropSpeed;
    public float dropRamp;
    public float lifetime;
}

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    private const float TurnRate = 720f;

    private static readonly List<EnemyBullet> active = new List<EnemyBullet>();

    private Rigidbody2D body;
    private BulletMotion motion;
    private Vector2 direction;
    private Vector2 launchStart;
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

        if (motion.lifetime > 0f && age >= motion.lifetime)
        {
            ObjectPooler.Release(gameObject);
            return;
        }

        if (motion.prayerMode)
        {
            ApplyPrayerMotion();
            return;
        }

        if (motion.redirectAfter > 0f && !redirected && age >= motion.redirectAfter) Redirect();

        ApplyMotion();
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
        launchStart = transform.position;
        dynamicMotion = motion.prayerMode
            || motion.lifetime > 0f
            || motion.slowTime > 0f
            || motion.redirectAfter > 0f
            || motion.swayAmplitude > 0f
            || motion.orientToVelocity;

        if (motion.prayerMode)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        ApplyMotion();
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

    private void ApplyPrayerMotion()
    {
        float dt = Time.fixedDeltaTime;

        if (age < motion.launchTime)
        {
            Vector2 next = LaunchPosition(Mathf.Min(age + dt, motion.launchTime));
            Vector2 velocity = (next - body.position) / dt;
            body.linearVelocity = velocity;

            if (velocity.sqrMagnitude > 0.0001f)
                TurnToward(Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f, dt);

            return;
        }

        float hangEnd = motion.launchTime + motion.hangTime;

        if (age < hangEnd)
        {
            body.position = motion.launchTarget;
            body.linearVelocity = Vector2.zero;
            TurnToward(180f, dt);
            return;
        }

        float elapsed = age - hangEnd;
        float ramp = motion.dropRamp > 0f ? Mathf.SmoothStep(0f, 1f, elapsed / motion.dropRamp) : 1f;
        body.linearVelocity = new Vector2(0f, -motion.dropSpeed * ramp);
        TurnToward(180f, dt);
    }

    private Vector2 LaunchPosition(float time)
    {
        float progress = Mathf.Clamp01(time / Mathf.Max(0.01f, motion.launchTime));
        float eased = 1f - (1f - progress) * (1f - progress) * (1f - progress);
        Vector2 position = Vector2.Lerp(launchStart, motion.launchTarget, eased);
        position.y += motion.launchArc * Mathf.Sin(Mathf.PI * progress);
        return position;
    }

    private void TurnToward(float degrees, float dt)
    {
        body.rotation = Mathf.MoveTowardsAngle(body.rotation, degrees, TurnRate * dt);
    }

    private void ApplyMotion()
    {
        Vector2 velocity = direction * CurrentSpeed();

        if (motion.swayAmplitude > 0f)
        {
            float lateral = motion.swayAmplitude * motion.swayFrequency
                * Mathf.Cos(motion.swayFrequency * age + motion.swayPhase);
            velocity += new Vector2(-direction.y, direction.x) * lateral;
        }

        body.linearVelocity = velocity;

        if (motion.orientToVelocity && velocity.sqrMagnitude > 0.0001f)
            body.rotation = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f;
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