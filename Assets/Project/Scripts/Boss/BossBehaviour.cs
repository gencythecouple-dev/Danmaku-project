using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BossAttackType
{
    AimedFan,
    Radial
}

[System.Serializable]
public class BossAttack
{
    public string note;
    public BossAttackType type = BossAttackType.AimedFan;
    [Range(1, 60)] public int bulletCount = 5;
    [Min(0.1f)] public float bulletSpeed = 4f;
    [Range(-45f, 45f)] public float angleStep = 10f;
    [Range(1, 80)] public int shots = 3;
    [Min(0.03f)] public float shotInterval = 0.3f;
    [Min(0f)] public float pauseAfter = 1f;
    [Range(1, 6)] public int layers = 1;
    [Min(0f)] public float layerSpeedStep = 0.8f;
    public bool mirrored;
    [Range(0f, 30f)] public float angleJitter;
    [Min(0f)] public float slowToSpeed;
    [Min(0f)] public float slowTime;
    [Min(0f)] public float redirectAfter;
    [Min(0f)] public float redirectSpeed = 5f;
    public bool runsAlongsideNext;
}

[System.Serializable]
public class BossPhase
{
    public string name = "Phase";
    [Range(0f, 1f)] public float endsAtHealthFraction = 0.66f;
    public BossAttack[] attacks;
}

[RequireComponent(typeof(EnemyMover), typeof(EnemyShooter), typeof(EnemyHealth))]
[RequireComponent(typeof(PlayfieldVulnerability))]
public class BossBehaviour : MonoBehaviour
{
    [SerializeField] private Renderer sizeSource;
    [SerializeField] private BossPhase[] phases;
    [SerializeField, Range(0.3f, 1f)] private float hoverHeightFraction = 0.78f;
    [SerializeField, Min(0.1f)] private float entrySpeed = 2.5f;
    [SerializeField, Min(0.1f)] private float driftSpeed = 1.5f;
    [SerializeField, Min(0f)] private float driftPause = 1.2f;
    [SerializeField, Min(0f)] private float settleDelay = 1f;
    [SerializeField, Min(0f)] private float transitionDuration = 1.5f;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip phaseChangeSound;
    [SerializeField] private AudioClip defeatSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 0.8f;

    private readonly List<Coroutine> running = new List<Coroutine>();
    private EnemyMover mover;
    private EnemyShooter shooter;
    private EnemyHealth health;
    private Coroutine mainRoutine;
    private Coroutine attackRoutine;
    private Coroutine driftRoutine;
    private int phaseIndex;

    public static BossBehaviour Current { get; private set; }

    public static event System.Action Defeated;

    public string PhaseName => phases != null && phases.Length > 0
        ? phases[Mathf.Clamp(phaseIndex, 0, phases.Length - 1)].name
        : string.Empty;

    public float PhaseHealthFraction
    {
        get
        {
            if (phases == null || phases.Length == 0) return 0f;

            int index = Mathf.Clamp(phaseIndex, 0, phases.Length - 1);
            float max = health.MaxHealth;
            float floor = FloorFraction(index) * max;
            float ceiling = CeilingFraction(index) * max;
            return Mathf.Clamp01((health.CurrentHealth - floor) / Mathf.Max(1f, ceiling - floor));
        }
    }

    private void Awake()
    {
        mover = GetComponent<EnemyMover>();
        shooter = GetComponent<EnemyShooter>();
        health = GetComponent<EnemyHealth>();
        if (sizeSource == null) sizeSource = GetComponentInChildren<Renderer>();
    }

    private void OnEnable()
    {
        Current = this;
        health.Died += OnDied;
        mainRoutine = StartCoroutine(Run());
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
        StopEverything();

        if (Current == this) Current = null;
    }

    private float FloorFraction(int index)
    {
        return index >= phases.Length - 1 ? 0f : phases[index].endsAtHealthFraction;
    }

    private float CeilingFraction(int index)
    {
        return index == 0 ? 1f : phases[index - 1].endsAtHealthFraction;
    }

    private void OnDied()
    {
        StopEverything();
        mover.Stop();
        EnemyBullet.ClearAll();
        SfxPlayer.Play(defeatSound, soundVolume);
        Defeated?.Invoke();
    }

    private void StopEverything()
    {
        if (mainRoutine != null) StopCoroutine(mainRoutine);
        mainRoutine = null;

        StopAttacks();
        StopDrift();
    }

    private void StopAttacks()
    {
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        attackRoutine = null;

        foreach (Coroutine performing in running)
            if (performing != null) StopCoroutine(performing);

        running.Clear();
    }

    private void StopDrift()
    {
        if (driftRoutine != null) StopCoroutine(driftRoutine);
        driftRoutine = null;
    }

    private IEnumerator Run()
    {
        PlayfieldBounds playfield = PlayfieldBounds.Current;

        if (playfield == null || phases == null || phases.Length == 0)
        {
            Debug.LogError("BossBehaviour: needs a PlayfieldBounds in the scene and at least one phase.", this);
            yield break;
        }

        Rect field = playfield.Bounds;
        float hoverY = field.yMin + field.height * hoverHeightFraction;
        Vector2 home = new Vector2(field.center.x, hoverY);
        float halfWidth = sizeSource != null ? sizeSource.bounds.extents.x : 0.5f;

        mover.MoveTo(home, entrySpeed);
        yield return new WaitUntil(() => mover.HasArrived);
        yield return new WaitForSeconds(settleDelay);

        for (phaseIndex = 0; phaseIndex < phases.Length; phaseIndex++)
        {
            BossPhase phase = phases[phaseIndex];
            float threshold = FloorFraction(phaseIndex) * health.MaxHealth;

            attackRoutine = StartCoroutine(RunAttacks(phase));
            driftRoutine = StartCoroutine(Drift(playfield, hoverY, halfWidth));

            yield return new WaitUntil(() => health.CurrentHealth <= threshold);

            StopAttacks();
            StopDrift();

            if (phaseIndex == phases.Length - 1) yield break;

            health.IsShielded = true;
            EnemyBullet.ClearAll();
            SfxPlayer.Play(phaseChangeSound, soundVolume);
            mover.MoveTo(home, entrySpeed);

            yield return new WaitForSeconds(transitionDuration);

            health.IsShielded = false;
        }
    }

    private IEnumerator RunAttacks(BossPhase phase)
    {
        if (phase.attacks == null || phase.attacks.Length == 0) yield break;

        while (true)
        {
            for (int i = 0; i < phase.attacks.Length; i++)
            {
                BossAttack attack = phase.attacks[i];
                Coroutine performing = StartCoroutine(PerformAttack(attack));
                running.Add(performing);

                if (attack.runsAlongsideNext && i < phase.attacks.Length - 1) continue;

                yield return performing;
                yield return new WaitForSeconds(attack.pauseAfter);
            }
        }
    }

    private IEnumerator PerformAttack(BossAttack attack)
    {
        SfxPlayer.Play(attackSound, soundVolume);

        var wait = new WaitForSeconds(attack.shotInterval);
        float spin = 0f;

        for (int shot = 0; shot < attack.shots; shot++)
        {
            Emit(attack, spin);
            spin = (spin + attack.angleStep) % 360f;
            yield return wait;
        }
    }

    private void Emit(BossAttack attack, float spin)
    {
        int count = Mathf.Max(1, Mathf.RoundToInt(attack.bulletCount * GameDifficulty.PatternDensity));
        int layers = Mathf.Max(1, attack.layers);

        for (int layer = 0; layer < layers; layer++)
        {
            BulletMotion motion = MotionFor(attack, attack.bulletSpeed + layer * attack.layerSpeedStep);

            if (attack.type == BossAttackType.AimedFan)
            {
                Vector2 aim = Rotate(shooter.AimDirection(), Random.Range(-attack.angleJitter, attack.angleJitter));
                shooter.FireSpread(aim, count, attack.angleStep, motion);
                continue;
            }

            float jitter = Random.Range(-attack.angleJitter, attack.angleJitter);
            shooter.FireRadial(count, spin + jitter, motion);

            if (attack.mirrored) shooter.FireRadial(count, -spin - jitter + 180f / count, motion);
        }
    }

    private static BulletMotion MotionFor(BossAttack attack, float speed)
    {
        return new BulletMotion
        {
            speed = speed,
            endSpeed = attack.slowToSpeed,
            slowTime = attack.slowTime,
            redirectAfter = attack.redirectAfter,
            redirectSpeed = attack.redirectSpeed,
            redirectRamp = 0.6f
        };
    }

    private static Vector2 Rotate(Vector2 direction, float degrees)
    {
        return Quaternion.Euler(0f, 0f, degrees) * direction;
    }

    private IEnumerator Drift(PlayfieldBounds playfield, float hoverY, float halfWidth)
    {
        var pause = new WaitForSeconds(driftPause);

        while (true)
        {
            Rect range = playfield.GetMovementBounds(new Vector2(halfWidth, 0f));
            float x = range.width > 0f ? Random.Range(range.xMin, range.xMax) : range.center.x;

            mover.MoveTo(new Vector2(x, hoverY), driftSpeed);
            yield return new WaitUntil(() => mover.HasArrived);
            yield return pause;
        }
    }
}