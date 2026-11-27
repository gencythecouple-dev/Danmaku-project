using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyMover), typeof(EnemyShooter), typeof(EnemyHealth))]
[RequireComponent(typeof(PlayfieldVulnerability))]
public class SideSweepBehaviour : MonoBehaviour
{
    [SerializeField] private Renderer sizeSource;
    [SerializeField, Min(0.1f)] private float sweepSpeed = 3f;
    [SerializeField, Min(0f)] private float shotInterval = 0.8f;
    [SerializeField, Min(0f)] private float exitPadding = 0.25f;

    private EnemyMover mover;
    private EnemyShooter shooter;
    private EnemyHealth health;
    private PlayfieldVulnerability vulnerability;
    private Coroutine routine;

    private void Awake()
    {
        mover = GetComponent<EnemyMover>();
        shooter = GetComponent<EnemyShooter>();
        health = GetComponent<EnemyHealth>();
        vulnerability = GetComponent<PlayfieldVulnerability>();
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
            Debug.LogError("SideSweepBehaviour: no PlayfieldBounds in the scene.", this);
            Destroy(gameObject);
            yield break;
        }

        Rect field = playfield.Bounds;
        Vector3 position = transform.position;
        Bounds visual = sizeSource != null ? sizeSource.bounds : new Bounds(position, Vector3.zero);

        bool movingRight = position.x < field.center.x;
        float exitX = movingRight
            ? field.xMax + (position.x - visual.min.x) + exitPadding
            : field.xMin - (visual.max.x - position.x) - exitPadding;

        mover.MoveTo(new Vector2(exitX, position.y), sweepSpeed);

        float nextShot = Time.time + shotInterval;

        while (!mover.HasArrived)
        {
            if (shotInterval > 0f && Time.time >= nextShot)
            {
                nextShot = Time.time + shotInterval;
                if (vulnerability.IsInsideField) shooter.FireAtTarget();
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}