using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int startingLives = 3;
    [SerializeField, Min(1)] private int maxLives = 8;
    [SerializeField, Min(0.1f)] private float invulnerabilityDuration = 2f;
    [SerializeField] private Collider2D hitbox;

    private int lives;
    private float invulnerableUntil;

    public event Action<int> LivesChanged;
    public event Action GameOver;

    public int Lives => lives;
    public bool IsAlive => lives > 0;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    private void Awake()
    {
        maxLives = Mathf.Max(maxLives, startingLives);
        lives = startingLives;

        if (hitbox == null) hitbox = GetComponentInChildren<CircleCollider2D>();
        if (hitbox == null) Debug.LogError("PlayerHealth: Hitbox collider is not assigned.", this);
    }

    public bool IsHitbox(Collider2D candidate)
    {
        return hitbox != null && candidate == hitbox;
    }

    public void GrantInvulnerability(float duration)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + duration);
    }

    public bool AddLife()
    {
        if (!IsAlive || lives >= maxLives) return false;

        lives++;
        LivesChanged?.Invoke(lives);
        return true;
    }

    public bool TryTakeHit()
    {
        if (!IsAlive || IsInvulnerable) return false;

        lives--;
        LivesChanged?.Invoke(lives);

        if (lives == 0)
        {
            GameOver?.Invoke();
            return true;
        }

        invulnerableUntil = Time.time + invulnerabilityDuration;
        return true;
    }
}