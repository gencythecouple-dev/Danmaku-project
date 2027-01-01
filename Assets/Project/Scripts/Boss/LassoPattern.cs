using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LassoPattern : BossPhasePattern
{
    [SerializeField] private EnemyBullet ropeBulletPrefab;
    [SerializeField] private EnemyBullet fanBulletPrefab;
    [SerializeField] private Vector2[] restAnchors = { new Vector2(-1.6f, 0.8f), new Vector2(1.6f, 0.8f) };
    [SerializeField, Min(0.5f)] private float ringRadius = 3f;
    [SerializeField, Min(0f)] private float restDuration = 0.8f;
    [SerializeField, Min(0.3f)] private float previewDuration = 1.2f;
    [SerializeField, Min(0.5f)] private float closeDuration = 2.5f;
    [SerializeField, Min(1f)] private float trapDuration = 4f;
    [SerializeField, Min(0.3f)] private float releaseDuration = 1.2f;
    [SerializeField] private float trapDegreesPerSecond = 34f;
    [SerializeField, Min(0.2f)] private float beadSpacing = 0.45f;
    [SerializeField, Min(0f)] private float beadWobble = 0.1f;
    [SerializeField, Range(3, 21)] private int fanRays = 13;
    [SerializeField, Range(3f, 20f)] private float fanSpacingDegrees = 10f;
    [SerializeField, Min(0.1f)] private float fanInterval = 0.25f;
    [SerializeField, Min(0.5f)] private float fanSpeed = 2.4f;
    [SerializeField, Min(0f)] private float stopFiringBeforeEnd = 0.8f;
    [SerializeField, Range(12, 96)] private int ghostCount = 48;
    [SerializeField, Range(0f, 1f)] private float ghostAlpha = 0.35f;
    [SerializeField] private Color ghostColor = new Color(1f, 0.8f, 0.4f, 1f);
    [SerializeField, Min(0.05f)] private float ghostSize = 0.14f;

    private static Sprite ghostSprite;

    private readonly List<SpriteRenderer> ghosts = new List<SpriteRenderer>();
    private readonly int[] nextBead = new int[2];
    private readonly Vector2[] fromPosition = new Vector2[2];
    private readonly Vector2[] releaseFrom = new Vector2[2];

    private Rect field;
    private Vector2 center;
    private float theta0;
    private float cycleStart;
    private float nextFan;
    private int perLantern;
    private bool ringCaptured;
    private bool releaseCaptured;

    public override IEnumerator Run(BossBehaviour boss)
    {
        PlayfieldBounds playfield = PlayfieldBounds.Current;

        if (playfield == null || fanBulletPrefab == null || restAnchors == null || restAnchors.Length == 0)
        {
            Debug.LogError("LassoPattern: needs a PlayfieldBounds, a Fan Bullet Prefab and Rest Anchors.", this);
            yield break;
        }

        List<BossLantern> lit = boss.LitLanterns();

        if (lit.Count < 2)
        {
            Debug.LogError("LassoPattern: needs two lit lanterns.", this);
            yield break;
        }

        BossLantern[] lanterns = { lit[0], lit[1] };
        field = playfield.Bounds;

        foreach (BossLantern lantern in lanterns) lantern.Reveal(0.3f);

        BuildGhosts();
        StartCycle(lanterns);

        float cycleLength = restDuration + previewDuration + closeDuration + trapDuration + releaseDuration;

        while (true)
        {
            float t = Time.time - cycleStart;
            UpdateCycle(boss, lanterns, t);

            if (t >= cycleLength) StartCycle(lanterns);

            yield return null;
        }
    }

    public override void Cancel()
    {
        HideGhosts();
    }

    private void OnDestroy()
    {
        foreach (SpriteRenderer ghost in ghosts)
            if (ghost != null) Destroy(ghost.gameObject);

        ghosts.Clear();
    }

    private void StartCycle(BossLantern[] lanterns)
    {
        cycleStart = Time.time;
        ringCaptured = false;
        releaseCaptured = false;
        nextBead[0] = 0;
        nextBead[1] = 0;
        nextFan = 0f;

        for (int i = 0; i < 2; i++) fromPosition[i] = lanterns[i].Position;

        HideGhosts();
    }

    private void UpdateCycle(BossBehaviour boss, BossLantern[] lanterns, float t)
    {
        float previewStart = restDuration;
        float closeStart = previewStart + previewDuration;
        float trapStart = closeStart + closeDuration;
        float trapEnd = trapStart + trapDuration;

        if (t < previewStart)
        {
            float progress = restDuration > 0f ? Smooth(t / restDuration) : 1f;

            for (int i = 0; i < 2; i++)
                lanterns[i].SetPosition(Vector2.Lerp(fromPosition[i], RestPosition(boss, i), progress));

            return;
        }

        if (!ringCaptured) CaptureRing(boss, lanterns);

        if (t < closeStart)
        {
            float progress = Smooth((t - previewStart) / previewDuration);

            for (int i = 0; i < 2; i++)
                lanterns[i].SetPosition(Vector2.Lerp(fromPosition[i], RingPoint(theta0 + i * Mathf.PI, 0f), progress));

            ShowGhosts(progress);
            return;
        }

        if (t < trapStart)
        {
            float u = Mathf.Clamp01((t - closeStart) / closeDuration);

            for (int i = 0; i < 2; i++)
                lanterns[i].SetPosition(RingPoint(theta0 + i * Mathf.PI + Mathf.PI * u, 0f));

            LayBeads(u, cycleStart + trapEnd);
            ShowUncoveredGhosts(u);
            return;
        }

        if (t < trapEnd)
        {
            float elapsed = t - trapStart;
            float spin = trapDegreesPerSecond * Mathf.Deg2Rad * elapsed;

            HideGhosts();

            for (int i = 0; i < 2; i++)
                lanterns[i].SetPosition(RingPoint(theta0 + i * Mathf.PI + Mathf.PI + spin, 0f));

            if (elapsed > trapDuration - stopFiringBeforeEnd) return;

            while (nextFan <= elapsed)
            {
                FireFans(lanterns);
                nextFan += fanInterval;
            }

            return;
        }

        if (!releaseCaptured)
        {
            releaseCaptured = true;
            for (int i = 0; i < 2; i++) releaseFrom[i] = lanterns[i].Position;
        }

        float release = Smooth((t - trapEnd) / releaseDuration);

        for (int i = 0; i < 2; i++)
            lanterns[i].SetPosition(Vector2.Lerp(releaseFrom[i], RestPosition(boss, i), release));
    }

    private void CaptureRing(BossBehaviour boss, BossLantern[] lanterns)
    {
        Vector2 player = PlayerTarget.Current != null ? PlayerTarget.Current.Position : field.center;
        float topLimit = Mathf.Max(field.yMin + 0.5f, boss.Center.y - 1f);

        center = new Vector2(
            Mathf.Clamp(player.x, field.xMin + 0.5f, field.xMax - 0.5f),
            Mathf.Clamp(player.y, field.yMin + 0.5f, topLimit));

        Vector2 toBoss = boss.Center - center;
        theta0 = Mathf.Atan2(toBoss.y, toBoss.x);
        perLantern = Mathf.Max(4, Mathf.RoundToInt(Mathf.PI * ringRadius / beadSpacing));

        for (int i = 0; i < 2; i++) fromPosition[i] = lanterns[i].Position;

        PlaceGhosts();
        ringCaptured = true;
    }

    private Vector2 RingPoint(float angle, float radialOffset)
    {
        return center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (ringRadius + radialOffset);
    }

    private Vector2 RestPosition(BossBehaviour boss, int index)
    {
        return boss.Center + restAnchors[index % restAnchors.Length];
    }

    private void LayBeads(float u, float expireTime)
    {
        EnemyBullet prefab = ropeBulletPrefab != null ? ropeBulletPrefab : fanBulletPrefab;

        for (int i = 0; i < 2; i++)
        {
            while (nextBead[i] < perLantern && u >= nextBead[i] / (float)perLantern)
            {
                int k = nextBead[i];
                float angle = theta0 + i * Mathf.PI + (k / (float)perLantern) * Mathf.PI;
                Vector2 position = RingPoint(angle, k % 2 == 0 ? beadWobble : -beadWobble);
                nextBead[i]++;

                if (!InsideField(position, 0.4f)) continue;

                BulletMotion motion = new BulletMotion { lifetime = Mathf.Max(0.1f, expireTime - Time.time) };
                EnemyBullet bead = ObjectPooler.Get(prefab, position, Quaternion.identity);
                bead.Initialize(Vector2.down, motion);
            }
        }
    }

    private void FireFans(BossLantern[] lanterns)
    {
        for (int i = 0; i < 2; i++)
        {
            Vector2 origin = lanterns[i].Position;
            Vector2 toCenter = (center - origin).normalized;

            for (int k = 0; k < fanRays; k++)
            {
                float offset = (k - (fanRays - 1) * 0.5f) * fanSpacingDegrees;
                Vector2 direction = Quaternion.Euler(0f, 0f, offset) * toCenter;

                BulletMotion motion = new BulletMotion { speed = fanSpeed, orientToVelocity = true };
                EnemyBullet bullet = ObjectPooler.Get(fanBulletPrefab, origin, Quaternion.identity);
                bullet.Initialize(direction, motion);
            }
        }
    }

    private bool InsideField(Vector2 position, float margin)
    {
        return position.x > field.xMin - margin && position.x < field.xMax + margin
            && position.y > field.yMin - margin && position.y < field.yMax + margin;
    }

    private static float Smooth(float x)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x));
    }

    private void BuildGhosts()
    {
        if (ghosts.Count > 0) return;

        Sprite sprite = GhostSprite();

        for (int i = 0; i < ghostCount; i++)
        {
            var ghost = new GameObject("LassoGhost");
            SpriteRenderer renderer = ghost.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 2;
            renderer.enabled = false;
            ghost.transform.localScale = Vector3.one * (ghostSize / sprite.bounds.size.x);
            ghosts.Add(renderer);
        }
    }

    private void PlaceGhosts()
    {
        for (int i = 0; i < ghosts.Count; i++)
        {
            float angle = theta0 + i * 2f * Mathf.PI / ghosts.Count;
            ghosts[i].transform.position = RingPoint(angle, 0f);
        }
    }

    private void ShowGhosts(float progress)
    {
        foreach (SpriteRenderer ghost in ghosts)
        {
            Color color = ghostColor;
            color.a = ghostAlpha * progress;
            ghost.color = color;
            ghost.enabled = true;
        }
    }

    private void ShowUncoveredGhosts(float u)
    {
        for (int i = 0; i < ghosts.Count; i++)
        {
            float relative = i * 2f * Mathf.PI / ghosts.Count;
            bool covered = relative <= Mathf.PI * u || (relative >= Mathf.PI && relative <= Mathf.PI + Mathf.PI * u);
            ghosts[i].enabled = !covered;
        }
    }

    private void HideGhosts()
    {
        foreach (SpriteRenderer ghost in ghosts)
            if (ghost != null) ghost.enabled = false;
    }

    private static Sprite GhostSprite()
    {
        if (ghostSprite != null) return ghostSprite;

        const int size = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[size * size];
        float middle = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Mathf.Sqrt((x - middle) * (x - middle) + (y - middle) * (y - middle)) / middle;
                float alpha = Mathf.Clamp01((1f - distance) * 3f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        ghostSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        return ghostSprite;
    }
}