using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyMover), typeof(EnemyShooter), typeof(EnemyHealth))]
[RequireComponent(typeof(PlayfieldVulnerability))]
public class DrifterBehaviour : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fallSpeed = 2f;
    [SerializeField, Min(0f)] private float swayWidth = 1f;
    [SerializeField, Min(0f)] private float swaySpeed = 1.5f;
    [SerializeField, Min(0f)] private float shotInterval = 1.5f;
    [SerializeField, Min(0f)] private float firstShotDelay = 0.8f;

    private EnemyMover mover;
    private EnemyShooter shooter;
    private EnemyHealth health;
    private PlayfieldVulnerability vulnerability;
    private Coroutine shootRoutine;
    private float startTime;

    private void Awake()
    {
        mover = GetComponent<EnemyMover>();
        shooter = GetComponent<EnemyShooter>();
        health = GetComponent<EnemyHealth>();
        vulnerability = GetComponent<PlayfieldVulnerability>();
    }

    private void OnEnable()
    {
        startTime = Time.time;
        health.Died += OnDied;

        if (shotInterval > 0f) shootRoutine = StartCoroutine(ShootLoop());
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
        StopShooting();
    }

    private void FixedUpdate()
    {
        if (!health.IsAlive) return;

        float t = Time.time - startTime;
        float sway = swayWidth * swaySpeed * Mathf.Cos(t * swaySpeed);
        mover.Drive(new Vector2(sway, -fallSpeed));
    }

    private void OnDied()
    {
        StopShooting();
        mover.Stop();
    }

    private void StopShooting()
    {
        if (shootRoutine == null) return;

        StopCoroutine(shootRoutine);
        shootRoutine = null;
    }

    private IEnumerator ShootLoop()
    {
        yield return new WaitForSeconds(firstShotDelay);
        var wait = new WaitForSeconds(shotInterval);

        while (true)
        {
            if (vulnerability.IsInsideField) shooter.FireAtTarget();
            yield return wait;
        }
    }
}
