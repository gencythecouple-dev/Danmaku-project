using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerBomb : MonoBehaviour
{
    [SerializeField, Min(0)] private int startingBombs = 3;
    [SerializeField, Min(0.5f)] private float maxRadius = 12f;
    [SerializeField, Min(0.1f)] private float expansionDuration = 1.5f;
    [SerializeField, Min(0f)] private float extraInvulnerability = 0.5f;
    [SerializeField] private BombBlast blastPrefab;

    private PlayerControls controls;
    private PlayerHealth health;
    private BombBlast blast;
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

        controls = new PlayerControls();
        ControlsSettings.Load(controls);
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();

        if (routine != null) StopCoroutine(routine);
        routine = null;
        bombing = false;

        if (blast != null) Destroy(blast.gameObject);
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (bombing || bombs <= 0 || !health.IsAlive || Time.timeScale <= 0f) return;

        if (controls.Player.Bomb.WasPressedThisFrame()) StartBomb();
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
        health.GrantInvulnerability(expansionDuration + extraInvulnerability);

        if (blastPrefab != null) blast = Instantiate(blastPrefab, transform.position, Quaternion.identity);

        float startTime = Time.time;
        float progress = 0f;

        while (progress < 1f)
        {
            progress = Mathf.Clamp01((Time.time - startTime) / expansionDuration);
            float radius = maxRadius * progress;
            Vector2 center = transform.position;

            EnemyBullet.ClearWithin(center, radius);
            if (blast != null) blast.SetState(center, radius, progress);

            yield return null;
        }

        if (blast != null) Destroy(blast.gameObject);
        blast = null;
        bombing = false;
        routine = null;
    }
}