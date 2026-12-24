using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BossPhase
{
    public string name = "Phase";
    [Range(0f, 1f)] public float endsAtHealthFraction = 0.66f;
    public BossPhasePattern pattern;
}

[RequireComponent(typeof(EnemyMover), typeof(EnemyHealth))]
[RequireComponent(typeof(PlayfieldVulnerability))]
public class BossBehaviour : MonoBehaviour
{
    [SerializeField] private BossPhase[] phases;
    [SerializeField] private BossLantern[] lanterns;
    [SerializeField, Range(0.3f, 1f)] private float hoverHeightFraction = 0.78f;
    [SerializeField, Min(0.1f)] private float entrySpeed = 2.5f;
    [SerializeField, Min(0f)] private float settleDelay = 1f;
    [SerializeField, Min(0.1f)] private float transitionDuration = 1.5f;
    [SerializeField, Min(0.5f)] private float regroupRadius = 2f;
    [SerializeField, Min(0f)] private float wanderRange = 2.5f;
    [SerializeField, Min(0.3f)] private float wanderMinStep = 1.2f;
    [SerializeField] private Vector2 wanderPause = new Vector2(0.8f, 2.5f);
    [SerializeField, Min(0.2f)] private float wanderMaxSpeed = 1.5f;
    [SerializeField, Min(0.1f)] private float wanderSmoothTime = 0.6f;
    [SerializeField] private AudioClip phaseChangeSound;
    [SerializeField] private AudioClip defeatSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 0.8f;

    private EnemyMover mover;
    private EnemyHealth health;
    private Rigidbody2D body;
    private Coroutine mainRoutine;
    private Coroutine patternRoutine;
    private Vector2 home;
    private float targetX;
    private float velocityX;
    private bool wandering;
    private int phaseIndex;

    public static BossBehaviour Current { get; private set; }

    public static event System.Action Defeated;

    public Vector2 Center => transform.position;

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
        health = GetComponent<EnemyHealth>();
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        Current = this;
        health.Died += OnDied;
        HideLanterns();
        mainRoutine = StartCoroutine(Run());
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
        StopEverything();

        if (Current == this) Current = null;
    }

    private void FixedUpdate()
    {
        if (!wandering || !health.IsAlive) return;

        Mathf.SmoothDamp(body.position.x, targetX, ref velocityX, wanderSmoothTime, wanderMaxSpeed, Time.fixedDeltaTime);
        mover.Drive(new Vector2(velocityX, (home.y - body.position.y) * 4f));
    }

    public List<BossLantern> LitLanterns()
    {
        var lit = new List<BossLantern>();
        if (lanterns == null) return lit;

        foreach (BossLantern lantern in lanterns)
            if (lantern != null && lantern.IsLit) lit.Add(lantern);

        return lit;
    }

    private void HideLanterns()
    {
        if (lanterns == null) return;

        foreach (BossLantern lantern in lanterns)
            if (lantern != null) lantern.Hide();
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

        foreach (BossLantern lantern in LitLanterns()) lantern.Extinguish();

        mover.Stop();
        EnemyBullet.ClearAll();
        SfxPlayer.Play(defeatSound, soundVolume);
        Defeated?.Invoke();
    }

    private void StopEverything()
    {
        wandering = false;
        StopAllCoroutines();
        mainRoutine = null;
        patternRoutine = null;
        CancelPatterns();
    }

    private void StopPattern()
    {
        if (patternRoutine != null) StopCoroutine(patternRoutine);
        patternRoutine = null;
        CancelPatterns();
    }

    private void CancelPatterns()
    {
        if (phases == null) return;

        foreach (BossPhase phase in phases)
            if (phase.pattern != null) phase.pattern.Cancel();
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
        home = new Vector2(field.center.x, field.yMin + field.height * hoverHeightFraction);

        mover.MoveTo(home, entrySpeed);
        yield return new WaitUntil(() => mover.HasArrived);
        yield return new WaitForSeconds(settleDelay);

        StartCoroutine(Wander(field));

        for (phaseIndex = 0; phaseIndex < phases.Length; phaseIndex++)
        {
            BossPhase phase = phases[phaseIndex];
            float threshold = FloorFraction(phaseIndex) * health.MaxHealth;

            if (phase.pattern != null) patternRoutine = StartCoroutine(phase.pattern.Run(this));
            else Debug.LogWarning($"BossBehaviour: phase '{phase.name}' has no pattern assigned.", this);

            yield return new WaitUntil(() => health.CurrentHealth <= threshold);

            StopPattern();

            if (phaseIndex == phases.Length - 1) yield break;

            health.IsShielded = true;
            EnemyBullet.ClearAll();

            List<BossLantern> lit = LitLanterns();
            if (lit.Count > 0) lit[0].Extinguish();

            SfxPlayer.Play(phaseChangeSound, soundVolume);

            yield return StartCoroutine(Regroup(LitLanterns(), transitionDuration));

            health.IsShielded = false;
        }
    }

    private IEnumerator Wander(Rect field)
    {
        float halfRange = Mathf.Min(wanderRange, field.width * 0.5f - 1f);

        targetX = home.x;
        velocityX = 0f;
        wandering = true;

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(wanderPause.x, wanderPause.y));

            float next = targetX;

            for (int tries = 0; tries < 10; tries++)
            {
                next = home.x + Random.Range(-halfRange, halfRange);
                if (Mathf.Abs(next - body.position.x) >= wanderMinStep) break;
            }

            targetX = next;

            float timeout = Time.time + 6f;
            yield return new WaitUntil(() => Mathf.Abs(body.position.x - targetX) < 0.05f || Time.time > timeout);
        }
    }

    private IEnumerator Regroup(List<BossLantern> group, float duration)
    {
        int count = group.Count;
        var from = new Vector2[count];

        for (int i = 0; i < count; i++) from[i] = group[i].Position;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));

            for (int i = 0; i < count; i++)
                group[i].SetPosition(Vector2.Lerp(from[i], RingPosition(i, count), progress));

            yield return null;
        }
    }

    private Vector2 RingPosition(int index, int count)
    {
        float radians = (90f + 360f * index / count) * Mathf.Deg2Rad;
        return Center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * regroupRadius;
    }
}