using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageRunner : MonoBehaviour
{
    [SerializeField] private StageData stage;
    [SerializeField] private FormationSpawner spawner;
    [SerializeField, Min(0f)] private float startDelay = 1f;

    private Coroutine routine;
    private float startTime;
    private bool bossDefeated;

    public event Action Completed;

    private float StageTime => Time.time - startTime;

    private void Awake()
    {
        if (stage == null) Debug.LogError("StageRunner: Stage is not assigned.", this);
        if (spawner == null) Debug.LogError("StageRunner: Spawner is not assigned.", this);
    }

    private void OnEnable()
    {
        if (stage == null || spawner == null) return;

        BossBehaviour.Defeated += OnBossDefeated;
        routine = StartCoroutine(Run());
    }

    private void OnDisable()
    {
        BossBehaviour.Defeated -= OnBossDefeated;

        if (routine == null) return;

        StopCoroutine(routine);
        routine = null;
    }

    private void OnBossDefeated()
    {
        bossDefeated = true;
    }

    private List<StageEvent> BuildSchedule()
    {
        var schedule = new List<StageEvent>();

        foreach (StageEvent source in stage.events)
        {
            int repeats = Mathf.Max(1, source.repeatCount);

            for (int i = 0; i < repeats; i++)
            {
                schedule.Add(new StageEvent
                {
                    note = source.note,
                    time = (source.time + i * source.repeatInterval) * stage.paceScale,
                    preset = source.preset,
                    waitForBossDefeat = source.waitForBossDefeat
                });
            }
        }

        schedule.Sort((a, b) => a.time.CompareTo(b.time));
        return schedule;
    }

    private IEnumerator Run()
    {
        List<StageEvent> events = BuildSchedule();

        yield return new WaitForSeconds(startDelay);
        startTime = Time.time;

        foreach (StageEvent stageEvent in events)
        {
            while (StageTime < stageEvent.time) yield return null;

            if (stageEvent.preset == null)
            {
                Debug.LogWarning($"StageRunner: event '{stageEvent.note}' at {stageEvent.time}s has no preset.", this);
                continue;
            }

            if (stageEvent.waitForBossDefeat) bossDefeated = false;

            spawner.Spawn(stageEvent.preset.formation);

            if (stageEvent.waitForBossDefeat) yield return new WaitUntil(() => bossDefeated);
        }

        yield return new WaitForSeconds(stage.finishDelay);

        Debug.Log($"{stage.stageName} complete");
        Completed?.Invoke();
    }
}