using UnityEngine;

public class GrazeZone : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField, Min(0)] private int pointsPerGraze = 50;

    private void Awake()
    {
        if (playerHealth == null) Debug.LogError("GrazeZone: Player Health is not assigned.", this);
    }

    public void OnBulletEntered(EnemyBullet bullet)
    {
        if (playerHealth != null && (!playerHealth.IsAlive || playerHealth.IsInvulnerable)) return;

        bullet.ArmGraze();
    }

    public void OnBulletExited(EnemyBullet bullet)
    {
        if (!bullet.ConsumeGraze()) return;

        ScoreKeeper keeper = ScoreKeeper.Current;
        if (keeper != null) keeper.AddGraze(pointsPerGraze);
    }
}