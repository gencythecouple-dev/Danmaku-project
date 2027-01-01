using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RainLayer
{
    public string name = "Layer";
    [Min(0f)] public float dropsPerSecond = 40f;
    [Min(0.5f)] public float dropSpeed = 3f;
    [Min(0f)] public float minDropSpacing = 0.6f;
    public int seedOffset;
    public EnemyBullet bulletPrefab;
}

public class PrayerRowsPattern : BossPhasePattern
{
    private struct Drop
    {
        public float x;
        public float time;
    }

    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField, Min(0f)] private float introDuration = 1.2f;
    [SerializeField] private Vector2[] lanternAnchors = { new Vector2(-2.7f, 0.5f), new Vector2(0f, 0.5f), new Vector2(2.7f, 0.5f) };
    [SerializeField, Min(0f)] private float lanternBob = 0.12f;
    [SerializeField, Min(0.5f)] private float bobPeriod = 3f;
    [SerializeField] private RainLayer[] layers = DefaultLayers();
    [SerializeField, Min(1f)] private float volleyInterval = 2f;
    [SerializeField, Range(1, 12)] private int repeatEveryVolleys = 6;
    [SerializeField] private int seed = 1000;
    [SerializeField, Min(0f)] private float edgeMargin = 0.1f;
    [SerializeField] private Vector2 launchTimeRange = new Vector2(0.5f, 0.8f);
    [SerializeField, Min(0f)] private float launchArc = 0.4f;
    [SerializeField, Min(0.5f)] private float offscreenMargin = 1.6f;
    [SerializeField, Range(0f, 0.2f)] private float dropSpeedJitter = 0.02f;
    [SerializeField, Min(0f)] private float dropRamp = 0.15f;

    private Rect field;

    public override IEnumerator Run(BossBehaviour boss)
    {
        PlayfieldBounds playfield = PlayfieldBounds.Current;

        if (playfield == null || lanternAnchors == null || lanternAnchors.Length == 0 || layers == null || layers.Length == 0)
        {
            Debug.LogError("PrayerRowsPattern: needs a PlayfieldBounds, Lantern Anchors and at least one Layer.", this);
            yield break;
        }

        if (bulletPrefab == null)
        {
            Debug.LogError("PrayerRowsPattern: Bullet Prefab is not assigned.", this);
            yield break;
        }

        List<BossLantern> lanterns = boss.LitLanterns();
        if (lanterns.Count == 0) yield break;

        field = playfield.Bounds;

        var cycles = new List<Drop>[layers.Length][];
        for (int l = 0; l < layers.Length; l++) cycles[l] = BuildCycle(layers[l]);

        float startTime = Time.time;
        var from = new Vector2[lanterns.Count];

        for (int i = 0; i < lanterns.Count; i++)
        {
            from[i] = lanterns[i].Position;
            lanterns[i].Reveal(introDuration * 0.6f);
        }

        float nextVolley = introDuration;
        int volleyIndex = 0;

        while (true)
        {
            float t = Time.time - startTime;

            for (int i = 0; i < lanterns.Count; i++)
            {
                Vector2 target = LanternPosition(boss.Center, i, t);
                Vector2 position = t < introDuration
                    ? Vector2.LerpUnclamped(from[i], target, EaseOutBack(t / introDuration))
                    : target;

                lanterns[i].SetPosition(position);
            }

            while (nextVolley <= t)
            {
                FireVolley(lanterns, cycles, volleyIndex);
                volleyIndex++;
                nextVolley += volleyInterval;
            }

            yield return null;
        }
    }

    private Vector2 LanternPosition(Vector2 center, int index, float t)
    {
        Vector2 anchor = lanternAnchors[index % lanternAnchors.Length];
        float bob = lanternBob * Mathf.Sin(2f * Mathf.PI * t / bobPeriod + index * 2.1f);
        return center + anchor + new Vector2(0f, bob);
    }

    private List<Drop>[] BuildCycle(RainLayer layer)
    {
        float cycleTime = volleyInterval * repeatEveryVolleys;
        float cycleLength = layer.dropSpeed * cycleTime;
        float left = field.xMin + edgeMargin;
        float width = field.width - edgeMargin * 2f;
        int target = Mathf.RoundToInt(layer.dropsPerSecond * cycleTime);
        float minSqr = layer.minDropSpacing * layer.minDropSpacing;

        var rng = new System.Random(seed + layer.seedOffset);
        var xs = new List<float>(target);
        var ss = new List<float>(target);

        for (int n = 0; n < target; n++)
        {
            for (int attempt = 0; attempt < 30; attempt++)
            {
                float x = left + Next(rng, 0f, 1f) * width;
                float s = Next(rng, 0f, cycleLength);

                if (TooClose(xs, ss, x, s, cycleLength, minSqr)) continue;

                xs.Add(x);
                ss.Add(s);
                break;
            }
        }

        var volleys = new List<Drop>[repeatEveryVolleys];
        for (int i = 0; i < volleys.Length; i++) volleys[i] = new List<Drop>();

        for (int i = 0; i < xs.Count; i++)
        {
            float time = ss[i] / layer.dropSpeed;
            int volley = Mathf.Min(repeatEveryVolleys - 1, Mathf.FloorToInt(time / volleyInterval));
            volleys[volley].Add(new Drop { x = xs[i], time = time - volley * volleyInterval });
        }

        return volleys;
    }

    private static bool TooClose(List<float> xs, List<float> ss, float x, float s, float cycleLength, float minSqr)
    {
        for (int i = 0; i < xs.Count; i++)
        {
            float dx = xs[i] - x;
            float dxSqr = dx * dx;
            if (dxSqr >= minSqr) continue;

            float ds = Mathf.Abs(ss[i] - s);
            ds = Mathf.Min(ds, cycleLength - ds);

            if (dxSqr + ds * ds < minSqr) return true;
        }

        return false;
    }

    private void FireVolley(List<BossLantern> lanterns, List<Drop>[][] cycles, int volleyIndex)
    {
        int cyclePosition = volleyIndex % repeatEveryVolleys;
        float settle = launchTimeRange.y + 0.1f;
        float skyY = field.yMax + offscreenMargin;

        for (int l = 0; l < layers.Length; l++)
        {
            RainLayer layer = layers[l];
            EnemyBullet prefab = layer.bulletPrefab != null ? layer.bulletPrefab : bulletPrefab;
            var rng = new System.Random(seed + layer.seedOffset + 1 + cyclePosition * 7919);

            foreach (Drop drop in cycles[l][cyclePosition])
            {
                int owner = rng.Next(lanterns.Count);
                float launch = Next(rng, launchTimeRange.x, launchTimeRange.y);
                float speed = layer.dropSpeed * (1f + dropSpeedJitter * Next(rng, -1f, 1f));

                BulletMotion motion = new BulletMotion
                {
                    prayerMode = true,
                    launchTarget = new Vector2(drop.x, skyY),
                    launchTime = launch,
                    launchArc = launchArc,
                    hangTime = Mathf.Max(0.05f, settle + drop.time - launch),
                    dropSpeed = speed,
                    dropRamp = dropRamp
                };

                EnemyBullet bullet = ObjectPooler.Get(prefab, lanterns[owner].Position, Quaternion.identity);
                bullet.Initialize(Vector2.down, motion);
            }
        }
    }

    private static RainLayer[] DefaultLayers()
    {
        return new[]
        {
            new RainLayer { name = "Slow curtain", dropsPerSecond = 40f, dropSpeed = 3f, minDropSpacing = 0.6f, seedOffset = 0 },
            new RainLayer { name = "Fast streaks", dropsPerSecond = 14f, dropSpeed = 5.5f, minDropSpacing = 1f, seedOffset = 2000 }
        };
    }

    [ContextMenu("Apply Default Layers")]
    private void ApplyDefaultLayers()
    {
        layers = DefaultLayers();
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private static float Next(System.Random rng, float min, float max)
    {
        return min + (float)rng.NextDouble() * (max - min);
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float shifted = x - 1f;
        return 1f + c3 * shifted * shifted * shifted + c1 * shifted * shifted;
    }
}