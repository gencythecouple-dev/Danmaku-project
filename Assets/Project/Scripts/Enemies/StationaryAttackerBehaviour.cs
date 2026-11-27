using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyMover), typeof(EnemyShooter), typeof(EnemyHealth))]
public class StationaryAttackerBehaviour : MonoBehaviour
{
    [SerializeField] private Renderer sizeSource;
    [SerializeField, Range(0.3f, 1f)] private float hoverHeightFraction = 0.75f;
    [SerializeField, Min(0.1f)] private float entrySpeed = 3f;
    [SerializeField, Min(0.1f)] private float exitSpeed = 4f;
    [SerializeField, Min(0f)] private float settleDelay = 0.5f;
    [SerializeField, Min(1)] private int attackCycles = 3;
    [SerializeField, Min(1)] private int shotsPerCycle = 3;
    [SerializeField, Min(0.05f)] private float shotInterval = 0.25f;
    [SerializeField, Min(0f)] private float cycleCooldown = 1f;
    [SerializeField, Min(0f)] private float exitPadding = 0.25f;

    private EnemyMover mover;
    private EnemyShooter shooter;
    private EnemyHealth health;
    private Coroutine routine;

    private void Awake()
    {
        mover = GetComponent<EnemyMover>();
        shooter = GetComponent<EnemyShooter>();
        health = GetComponent<EnemyHealth>();
        if (sizeSource == null) sizeSource = GetComponentInChildren<Renderer>();
    }

    private void OnEnable()
    {
        health.Died += OnDied;
        routine = StartCoroutine(Run());
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
        StopRoutine();
    }

    private void OnDied()
    {
        StopRoutine();
        mover.Stop();
    }

    private void StopRoutine()
    {
        if (routine == null) return;

        StopCoroutine(routine);
        routine = null;
    }

    private IEnumerator Run()
    {
        PlayfieldBounds playfield = PlayfieldBounds.Current;
        if (playfield == null)
        {
            Debug.LogError("StationaryAttackerBehaviour: no PlayfieldBounds in the scene.", this);
            yield break;
        }

        Rect field = playfield.Bounds;
        float hoverY = field.yMin + field.height * hoverHeightFraction;

        mover.MoveTo(new Vector2(transform.position.x, hoverY), entrySpeed);
        yield return new WaitUntil(() => mover.HasArrived);
        yield return new WaitForSeconds(settleDelay);

        var shotWait = new WaitForSeconds(shotInterval);
        var cycleWait = new WaitForSeconds(cycleCooldown);

        for (int cycle = 0; cycle < attackCycles; cycle++)
        {
            for (int shot = 0; shot < shotsPerCycle; shot++)
            {
                shooter.FireAtTarget();
                yield return shotWait;
            }

            yield return cycleWait;
        }

        float bottomOffset = sizeSource != null ? transform.position.y - sizeSource.bounds.min.y : 0f;
        float exitY = field.yMax + bottomOffset + exitPadding;

        mover.MoveTo(new Vector2(transform.position.x, exitY), exitSpeed);
        yield return new WaitUntil(() => mover.HasArrived);

        Destroy(gameObject);
    }
}