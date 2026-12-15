using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LanternMotion
{
    public Vector2 anchor = new Vector2(0f, 0.5f);
    public Vector2 amplitude = new Vector2(1.8f, 0f);
    [Min(0.5f)] public float period = 6f;
    public float phaseDegrees;
    [Min(0.1f)] public float speedMultiplier = 1f;

    public Vector2 Evaluate(float time)
    {
        float angle = 2f * Mathf.PI * time * speedMultiplier / period + phaseDegrees * Mathf.Deg2Rad;
        return anchor + new Vector2(amplitude.x * Mathf.Sin(angle), amplitude.y * Mathf.Cos(angle));
    }
}

public class OfudaWeavePattern : BossPhasePattern
{
    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField, Min(0f)] private float introDuration = 1.2f;
    [SerializeField] private LanternMotion[] motions = PhaseShifted();
    [SerializeField, Min(0.2f)] private float minLanternSpacing = 1.4f;
    [SerializeField, Min(0f)] private float fieldMargin = 0.3f;
    [SerializeField, Range(1, 7)] private int columnsPerLantern = 3;
    [SerializeField, Min(0.2f)] private float columnSpacing = 0.9f;
    [SerializeField, Min(0.05f)] private float columnInterval = 0.2f;
    [SerializeField, Min(0.5f)] private float weaveSpeed = 3f;
    [SerializeField, Min(0f)] private float weaveSwayAmplitude = 0.45f;
    [SerializeField, Min(0.1f)] private float weaveSwayFrequency = 4f;
    [SerializeField, Min(0f)] private float maxCatchUp = 0.08f;

    private Rect field;
    private float startTime;

    public override IEnumerator Run(BossBehaviour boss)
    {
        PlayfieldBounds playfield = PlayfieldBounds.Current;

        if (playfield == null || bulletPrefab == null || motions == null || motions.Length == 0)
        {
            Debug.LogError("OfudaWeavePattern: needs a PlayfieldBounds, a Bullet Prefab and at least one Motion entry.", this);
            yield break;
        }

        List<BossLantern> lanterns = boss.LitLanterns();
        if (lanterns.Count == 0) yield break;

        field = playfield.Bounds;
        startTime = Time.time;

        var from = new Vector2[lanterns.Count];

        for (int i = 0; i < lanterns.Count; i++)
        {
            from[i] = lanterns[i].Position;
            lanterns[i].Reveal(introDuration * 0.6f);
        }

        float nextVolley = introDuration;

        while (true)
        {
            float t = Time.time - startTime;
            Vector2[] targets = LanternPositions(boss.Center, lanterns.Count, t);

            for (int i = 0; i < lanterns.Count; i++)
            {
                Vector2 position = t < introDuration
                    ? Vector2.LerpUnclamped(from[i], targets[i], EaseOutBack(t / introDuration))
                    : targets[i];

                lanterns[i].SetPosition(position);
            }

            while (nextVolley <= t)
            {
                if (t - nextVolley <= maxCatchUp) FireVolley(boss.Center, lanterns.Count, nextVolley);
                nextVolley += columnInterval;
            }

            yield return null;
        }
    }

    private Vector2[] LanternPositions(Vector2 center, int count, float t)
    {
        var positions = new Vector2[count];

        for (int i = 0; i < count; i++)
            positions[i] = center + motions[i % motions.Length].Evaluate(t);

        for (int pass = 0; pass < 3; pass++)
        {
            for (int i = 0; i < count - 1; i++)
            {
                float gap = positions[i + 1].x - positions[i].x;
                if (gap >= minLanternSpacing) continue;

                float push = (minLanternSpacing - gap) * 0.5f;
                positions[i].x -= push;
                positions[i + 1].x += push;
            }
        }

        float left = field.xMin + fieldMargin;
        float right = field.xMax - fieldMargin;

        for (int i = 0; i < count; i++)
            positions[i].x = Mathf.Clamp(positions[i].x, left, right);

        return positions;
    }

    private void FireVolley(Vector2 center, int count, float volleyTime)
    {
        Vector2[] positions = LanternPositions(center, count, volleyTime);

        for (int i = 0; i < count; i++)
        {
            for (int k = 0; k < columnsPerLantern; k++)
            {
                float offset = (k - (columnsPerLantern - 1) * 0.5f) * columnSpacing;
                Vector2 origin = positions[i] + new Vector2(offset, 0f);
                float phase = ((i * columnsPerLantern + k) % 2) * Mathf.PI;

                BulletMotion motion = new BulletMotion
                {
                    speed = weaveSpeed,
                    swayAmplitude = weaveSwayAmplitude,
                    swayFrequency = weaveSwayFrequency,
                    swayPhase = phase,
                    orientToVelocity = true
                };

                EnemyBullet bullet = ObjectPooler.Get(bulletPrefab, origin, Quaternion.identity);
                bullet.Initialize(Vector2.down, motion);
            }
        }
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float shifted = x - 1f;
        return 1f + c3 * shifted * shifted * shifted + c1 * shifted * shifted;
    }

    private static LanternMotion Make(float anchorX, float amplitude, float period, float phase, float multiplier)
    {
        return new LanternMotion
        {
            anchor = new Vector2(anchorX, 0.5f),
            amplitude = new Vector2(amplitude, 0f),
            period = period,
            phaseDegrees = phase,
            speedMultiplier = multiplier
        };
    }

    private static LanternMotion[] PhaseShifted()
    {
        return new[] { Make(-2.7f, 1.8f, 6f, 0f, 1f), Make(0f, 1.8f, 6f, 120f, 1f), Make(2.7f, 1.8f, 6f, 240f, 1f) };
    }

    private static LanternMotion[] Sync()
    {
        return new[] { Make(-2.7f, 1.8f, 6f, 0f, 1f), Make(0f, 1.8f, 6f, 0f, 1f), Make(2.7f, 1.8f, 6f, 0f, 1f) };
    }

    private static LanternMotion[] MirrorAndCounter()
    {
        return new[] { Make(-2.7f, 1.6f, 7f, 0f, 1f), Make(0f, 0.9f, 7f, 0f, 2f), Make(2.7f, 1.6f, 7f, 180f, 1f) };
    }

    private void Apply(LanternMotion[] preset)
    {
        motions = preset;
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    [ContextMenu("Apply Preset: Phase-Shifted")]
    private void ApplyPhaseShifted()
    {
        Apply(PhaseShifted());
    }

    [ContextMenu("Apply Preset: Sync")]
    private void ApplySync()
    {
        Apply(Sync());
    }

    [ContextMenu("Apply Preset: Mirror And Counter")]
    private void ApplyMirrorAndCounter()
    {
        Apply(MirrorAndCounter());
    }
}