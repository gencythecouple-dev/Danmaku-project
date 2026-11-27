using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerBomb : MonoBehaviour
{
    [SerializeField, Min(0)] private int startingBombs = 3;
    [SerializeField] private Key bombKey = Key.X;
    [SerializeField, Min(0.1f)] private float duration = 2.5f;
    [SerializeField, Min(0.05f)] private float tickInterval = 0.25f;
    [SerializeField, Min(1)] private int damagePerTick = 1;
    [SerializeField, Min(0f)] private float extraInvulnerability = 0.5f;
    [SerializeField] private BombBlast blastPrefab;

    private PlayerHealth health;
    private Coroutine routine;
    private int bombs;
    private bool bombing;

    public event Action<int> BombsChanged;

    public int Bombs => bombs;
    public bool IsBombing => bombing;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        bombs = startingBombs;
    }

    private void OnDisable()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        bombing = false;
    }

    private void Update()
    {
        if (bombing || bombs <= 0 || !health.IsAlive) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard[bombKey].wasPressedThisFrame) StartBomb();
    }

    private void StartBomb()
    {
        bombs--;
        BombsChanged?.Invoke(bombs);
        routine = StartCoroutine(BombRoutine());
    }

    private IEnumerator BombRoutine()
    {
        bombing = true;
        health.GrantInvulnerability(duration + extraInvulnerability);

        if (blastPrefab != null)
        {
            BombBlast blast = Instantiate(blastPrefab, transform.position, Quaternion.identity);
            blast.Play(duration);
        }

        var wait = new WaitForSeconds(tickInterval);
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            EnemyBullet.ClearAll();
            DamageEnemies();
            yield return wait;
        }

        bombing = false;
        routine = null;
    }

    private void DamageEnemies()
    {
        IReadOnlyList<EnemyHealth> enemies = EnemyHealth.Active;

        for (int i = enemies.Count - 1; i >= 0; i--) enemies[i].TakeDamage(damagePerTick);
    }
}