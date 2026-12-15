using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrayerRowsPattern : BossPhasePattern
{
    private struct PendingPaper
    {
        public float time;
        public int slot;
    }

    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField, Min(0f)] private float introDuration = 1.2f;
    [SerializeField] private Vector2[] lanternAnchors = { new Vector2(-2.7f, 0.5f), new Vector2(0f, 0.5f), new Vector2(2.7f, 0.5f) };
    [SerializeField, Min(0f)] private float lanternBob = 0.12f;
    [SerializeField, Min(0.5f)] private float bobPeriod = 3f;
    [SerializeField, Range(4, 40)] private int bulletsPerShot = 18;
    [SerializeField, Min(0f)] private float edgeMargin = 0.3f;
    [SerializeField, Min(0.3f)] private float gapWidth = 1.8f;
    [SerializeField] private float[] gapCenters = { -0.5f, -0.17f, 0.17f, 0.5f, 0.17f, -0.17f };
    [SerializeField, Min(0.3f)] private float rowInterval = 1f;
    [SerializeField, Min(0.1f)] private float launchTime = 0.6f;
    [SerializeField, Min(0f)] private float launchArc = 0.5f;
    [SerializeField, Min(0f)] private float hangTime = 0.35f;
    [SerializeField, Min(0.5f)] private float dropSpeed = 3.5f;
    [SerializeField, Min(0f)] private float dropRamp = 0.3f;
    [SerializeField, Min(0f)] private float rippleDelay = 0f;
    [SerializeField, Min(0f)] private float ceilingMargin = 0.7f;
    [SerializeField, Min(0f)] private float ceilingWave = 0.15f;

    public override IEnumerator Run(BossBehaviour boss)
    {
        PlayfieldBounds playfield = PlayfieldBounds.Current;

        if (playfield == null || bulletPrefab == null || lanternAnchors == null || lanternAnchors.Length == 0
            || gapCenters == null || gapCenters.Length == 0)
        {
            Debug.LogError("PrayerRowsPattern: needs a PlayfieldBounds, a Bullet Prefab, Lantern Anchors and Gap Centers.", this);
            yield break;
        }

        List<BossLantern> lanterns = boss.LitLanterns();
        if (lanterns.Count == 0) yield break;

        Rect field = playfield.Bounds;
        float halfUsable = field.width * 0.5f - edgeMargin;
        float[] slotX = BuildSlots(field, halfUsable);
        float ceilingY = field.yMax - ceilingMargin;
        float startTime = Time.time;

        var from = new Vector2[lanterns.Count];

        for (int i = 0; i < lanterns.Count; i++)
        {
            from[i] = lanterns[i].Position;
            lanterns[i].Reveal(introDuration * 0.6f);
        }

        var pending = new List<PendingPaper>();
        float nextRow = introDuration;
        int rowIndex = 0;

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

            while (nextRow <= t)
            {
                float gapX = field.center.x + gapCenters[rowIndex % gapCenters.Length] * halfUsable;
                QueueRow(pending, slotX, gapX, nextRow);
                rowIndex++;
                nextRow += rowInterval;
            }

            for (int p = pending.Count - 1; p >= 0; p--)
            {
                if (pending[p].time > t) continue;

                Launch(pending[p].slot, slotX, ceilingY, lanterns, boss.Center);
                pending.RemoveAt(p);
            }

            yield return null;
        }
    }

    private float[] BuildSlots(Rect field, float halfUsable)
    {
        int count = Mathf.Max(2, bulletsPerShot);
        float spacing = halfUsable * 2f / (count - 1);

        var slots = new float[count];
        for (int i = 0; i < count; i++) slots[i] = field.center.x - halfUsable + i * spacing;

        return slots;
    }

    private Vector2 LanternPosition(Vector2 center, int index, float t)
    {
        Vector2 anchor = lanternAnchors[index % lanternAnchors.Length];
        float bob = lanternBob * Mathf.Sin(2f * Mathf.PI * t / bobPeriod + index * 2.1f);
        return center + anchor + new Vector2(0f, bob);
    }

    private void QueueRow(List<PendingPaper> pending, float[] slotX, float gapX, float rowTime)
    {
        float halfGap = gapWidth * 0.5f;
        int fired = 0;

        for (int i = 0; i < slotX.Length; i++)
        {
            if (Mathf.Abs(slotX[i] - gapX) <= halfGap) continue;

            pending.Add(new PendingPaper { time = rowTime + fired * rippleDelay, slot = i });
            fired++;
        }
    }

    private void Launch(int slot, float[] slotX, float ceilingY, List<BossLantern> lanterns, Vector2 center)
    {
        int owner = NearestLantern(slotX[slot], lanterns.Count, center);
        Vector2 origin = lanterns[owner].Position;
        float wave = Mathf.Sin(slot * 1.7f) * ceilingWave;

        BulletMotion motion = new BulletMotion
        {
            prayerMode = true,
            launchTarget = new Vector2(slotX[slot], ceilingY + wave),
            launchTime = launchTime,
            launchArc = launchArc,
            hangTime = hangTime,
            dropSpeed = dropSpeed,
            dropRamp = dropRamp
        };

        EnemyBullet bullet = ObjectPooler.Get(bulletPrefab, origin, Quaternion.identity);
        bullet.Initialize(Vector2.down, motion);
    }

    private int NearestLantern(float x, int count, Vector2 center)
    {
        int best = 0;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            float anchorX = center.x + lanternAnchors[i % lanternAnchors.Length].x;
            float distance = Mathf.Abs(x - anchorX);

            if (distance >= bestDistance) continue;

            bestDistance = distance;
            best = i;
        }

        return best;
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float shifted = x - 1f;
        return 1f + c3 * shifted * shifted * shifted + c1 * shifted * shifted;
    }
}