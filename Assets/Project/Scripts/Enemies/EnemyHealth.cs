using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField, Min(0f)] private float deathDelay = 0.1f;

    private int currentHealth;
    private Collider2D[] colliders;

    public event Action<int> Damaged;
    public event Action Died;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0;
    public bool IsInvulnerable { get; set; }
    public bool IsShielded { get; set; }
    public bool CanTakeDamage => IsAlive && !IsInvulnerable && !IsShielded;

    private void Awake()
    {
        currentHealth = maxHealth;
        colliders = GetComponentsInChildren<Collider2D>();
    }

    public void TakeDamage(int amount)
    {
        if (!CanTakeDamage || amount <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        Damaged?.Invoke(amount);

        if (currentHealth > 0) return;

        foreach (Collider2D col in colliders) col.enabled = false;
        Died?.Invoke();
        Destroy(gameObject, deathDelay);
    }
}