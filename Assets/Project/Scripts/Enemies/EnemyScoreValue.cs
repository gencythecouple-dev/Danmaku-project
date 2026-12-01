using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyScoreValue : MonoBehaviour
{
    [SerializeField, Min(0)] private int pointsOnKill = 100;
    [SerializeField, Min(0)] private int pointsPerHit = 10;

    private EnemyHealth health;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    private void OnDamaged(int amount)
    {
        Award(pointsPerHit);
    }

    private void OnDied()
    {
        Award(pointsOnKill);
    }

    private static void Award(int points)
    {
        ScoreKeeper keeper = ScoreKeeper.Current;
        if (keeper != null) keeper.Add(points);
    }
}